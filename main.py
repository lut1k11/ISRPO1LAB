import os
import sqlite3
import json
import requests
import asyncio
import aiosqlite
from aiogram import Bot, Dispatcher, executor, types
from aiogram.contrib.fsm_storage.memory import MemoryStorage
from aiogram.types import InlineKeyboardMarkup, InlineKeyboardButton
from aiogram.utils.callback_data import CallbackData
from aiogram.dispatcher import FSMContext
from aiogram.dispatcher.filters.state import State, StatesGroup
from keep_alive import keep_alive  # Добавляем импорт
# Определение состояний
class Form(StatesGroup):
    waiting_for_ttv_username = State()
    waiting_for_tgc_id = State()
    waiting_for_client_id = State()
    waiting_for_client_secret = State()

API_TOKEN = '7007234346:AAGgt_wFp0RG-qP2zpIkTvKmGW6gC1rrhl0'
ADMIN_USER_ID = 714912359

bot = Bot(token=API_TOKEN)
storage = MemoryStorage()
dp = Dispatcher(bot, storage=storage)

# Database setup
conn = sqlite3.connect('subscriptions.db')
cursor = conn.cursor()

cursor.execute("""
CREATE TABLE IF NOT EXISTS users (
    id INTEGER PRIMARY KEY,
    user_id INTEGER NOT NULL UNIQUE,
    tgc_id INTEGER NOT NULL,
    username TEXT NOT NULL UNIQUE,
    subscribed INTEGER NOT NULL DEFAULT 0,
    username_ttv TEXT NOT NULL,
    client_id TEXT NOT NULL,
    client_secret TEXT NOT NULL
)
""")
conn.commit()

cb = CallbackData('action', 'type')  # Создаем CallbackData для обработки инлайн-кнопок

@dp.message_handler(commands=['start'])
async def send_welcome(message: types.Message):
    keyboard = InlineKeyboardMarkup(row_width=1)
    keyboard.add(InlineKeyboardButton("ttv & tg data", callback_data=cb.new(type='ttv_tg_data')),
                 InlineKeyboardButton("Subscribe", callback_data=cb.new(type='subscribe')),
                 InlineKeyboardButton("Run bot", callback_data=cb.new(type='run_bot')))
    await message.answer("Добро пожаловать! Выберите опцию:", reply_markup=keyboard)

@dp.callback_query_handler(cb.filter(type='ttv_tg_data'))
async def ttv_tg_data(callback_query: types.CallbackQuery):
    user_id = callback_query.from_user.id
    cursor.execute("SELECT subscribed FROM users WHERE user_id = ?", (user_id,))
    result = cursor.fetchone()
    if result and result[0] == 1:
        await bot.send_message(user_id, "Введите ваш никнейм на Twitch:")
        await Form.waiting_for_ttv_username.set()
    else:
        await bot.send_message(user_id, "У вас нет активной подписки.")

@dp.message_handler(state=Form.waiting_for_ttv_username)
async def process_ttv_username(message: types.Message, state: FSMContext):
    user_id = message.from_user.id
    ttv_username = message.text
    await state.update_data(ttv_username=ttv_username)
    await bot.send_message(user_id, "Теперь введите ваш ID чата в Telegram:")
    await Form.waiting_for_tgc_id.set()

@dp.message_handler(state=Form.waiting_for_tgc_id)
async def process_tgc_id(message: types.Message, state: FSMContext):
    user_id = message.from_user.id
    tgc_id = message.text
    await state.update_data(tgc_id=tgc_id)
    await bot.send_message(user_id, "Введите ваш Client ID:")
    await Form.waiting_for_client_id.set()

@dp.message_handler(state=Form.waiting_for_client_id)
async def process_client_id(message: types.Message, state: FSMContext):
    user_id = message.from_user.id
    client_id = message.text
    await state.update_data(client_id=client_id)
    await bot.send_message(user_id, "Введите ваш Client Secret:")
    await Form.waiting_for_client_secret.set()

@dp.message_handler(state=Form.waiting_for_client_secret)
async def process_client_secret(message: types.Message, state: FSMContext):
    user_id = message.from_user.id
    client_secret = message.text

    user_data = await state.get_data()
    ttv_username = user_data['ttv_username']
    tgc_id = user_data['tgc_id']
    client_id = user_data['client_id']

    cursor.execute("UPDATE users SET username_ttv = ?, tgc_id = ?, client_id = ?, client_secret = ? WHERE user_id = ?",
                   (ttv_username, tgc_id, client_id, client_secret, user_id))
    conn.commit()
    await state.finish()
    await message.answer("Данные сохранены успешно.")

@dp.callback_query_handler(cb.filter(type='subscribe'))
async def subscribe(callback_query: types.CallbackQuery):
    user_id = callback_query.from_user.id
    cursor.execute("SELECT subscribed FROM users WHERE user_id = ?", (user_id,))
    result = cursor.fetchone()
    if result and result[0] == 1:
        await callback_query.answer("У вас уже есть подписка.")
    else:
        keyboard = InlineKeyboardMarkup(row_width=1)
        keyboard.add(InlineKeyboardButton("Оплатил", callback_data=cb.new(type='payment_confirmed')))
        await bot.send_message(user_id, "Оплатите подписку: ссылка", reply_markup=keyboard)
        await callback_query.answer()

@dp.callback_query_handler(cb.filter(type='payment_confirmed'))
async def payment_confirmed(callback_query: types.CallbackQuery):
    user_id = callback_query.from_user.id
    username = callback_query.from_user.username

    cursor.execute("SELECT username FROM users WHERE user_id = ?", (user_id,))
    result = cursor.fetchone()
    if not result:
        cursor.execute("INSERT INTO users (user_id, username, subscribed, tgc_id, username_ttv, client_id, client_secret) VALUES (?, ?, 0, '', '', '', '')", (user_id, username))
    conn.commit()
    await callback_query.answer("Ваши данные сохранены, но подписка не активирована.")
    await bot.send_message(ADMIN_USER_ID, f"Пользователь @{username} оплатил подписку.")

@dp.callback_query_handler(cb.filter(type='run_bot'))
async def run_bot(callback_query: types.CallbackQuery):
    user_id = callback_query.from_user.id
    cursor.execute("SELECT subscribed FROM users WHERE user_id = ?", (user_id,))
    result = cursor.fetchone()
    if result and result[0] == 1:
        # Поменяем кнопку Run bot на Stop bot
        keyboard = InlineKeyboardMarkup(row_width=1)
        keyboard.add(InlineKeyboardButton("Stop bot", callback_data=cb.new(type='stop_bot')))
        await bot.edit_message_text("Бот запущен.", callback_query.message.chat.id, callback_query.message.message_id, reply_markup=keyboard)
        # Запускаем асинхронный процесс проверки трансляции
        asyncio.create_task(check_broadcast(user_id))
    else:
        await callback_query.answer("У вас нет активной подписки!")

@dp.callback_query_handler(cb.filter(type='stop_bot'))
async def stop_bot(callback_query: types.CallbackQuery):
    user_id = callback_query.from_user.id
    stop_thread[user_id] = True  # Останавливаем поток проверки трансляции
    # Поменяем кнопку Stop bot на Run bot
    keyboard = InlineKeyboardMarkup(row_width=1)
    keyboard.add(InlineKeyboardButton("Run bot", callback_data=cb.new(type='run_bot')))
    await bot.edit_message_text("Бот остановлен.", callback_query.message.chat.id, callback_query.message.message_id, reply_markup=keyboard)

@dp.message_handler(commands=['add'])
async def add_subscription(message: types.Message):
    if message.from_user.id != ADMIN_USER_ID:
        await message.answer("У вас нет прав для выполнения этой команды.")
        return

    parts = message.text.split()
    if len(parts) != 2 or not parts[1].startswith('@'):
        await message.answer("Ошибка: неверный формат команды. Используйте /add @username.")
        return

    username = parts[1][1:]  # Убираем '@' из username
    try:
        async with aiosqlite.connect('subscriptions.db') as db:
            async with db.execute("SELECT subscribed FROM users WHERE username = ?", (username,)) as cursor:
                result = await cursor.fetchone()
            if result:
                if result[0] == 1:
                    # Если подписка активна, то отбираем ее
                    await db.execute("UPDATE users SET subscribed = 0 WHERE username = ?", (username,))
                    await message.answer(f"Подписка у пользователя @{username} отменена.")
                else:
                    # Если подписка неактивна, то выдаем ее
                    await db.execute("UPDATE users SET subscribed = 1 WHERE username = ?", (username,))
                    await message.answer(f"Пользователю @{username} выдана подписка.")
            else:
                await message.answer(f"Пользователь @{username} не найден в базе данных.")
            
            await db.commit()
    except Exception as e:
        await message.answer(f"Ошибка: {str(e)}")


stop_thread = {}

async def send_message_to_group(channelName, client_id, client_secret, chat_id):
    message_sent = False  # Флаг для отслеживания отправки сообщения

    async def send_message():
        nonlocal message_sent
        message = f"https://www.twitch.tv/{channelName}"
        url = f'https://api.twitch.tv/helix/streams?user_login={channelName}'
        headers = {
            'Client-ID': client_id,
            'Authorization': f'Bearer {client_secret}'
        }
        response = requests.get(url, headers=headers)
        dat = response.json()
        if dat['data']:  # Если есть данные о текущей трансляции
            if not message_sent:  # Если сообщение еще не было отправлено
                await bot.send_message(chat_id, message)
                message_sent = True
        else:
            message_sent = False  # Если трансляция выключена, сбросить флаг отправки сообщения

    return send_message

async def check_broadcast(user_id):
    global stop_thread
    async with aiosqlite.connect('subscriptions.db') as db:
        async with db.execute("SELECT username_ttv, tgc_id, client_id, client_secret FROM users WHERE user_id = ?", (user_id,)) as cursor:
            data = await cursor.fetchone()

    if data:
        username_ttv = data[0]
        tgc_id = data[1]
        client_id = data[2]
        client_secret = data[3]
        send_message_func = await send_message_to_group(username_ttv, client_id, client_secret, tgc_id)
        stop_thread[user_id] = False  # Сбрасываем флаг остановки

        while not stop_thread[user_id]:
            await send_message_func()
            await asyncio.sleep(10)  # Проверка каждую минуту
keep_alive()
            
if __name__ == '__main__':
    executor.start_polling(dp, skip_updates=True)
