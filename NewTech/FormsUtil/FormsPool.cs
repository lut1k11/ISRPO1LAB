namespace NewTech.FormsUtil
{
    public static class FormsPool
    {
        private static readonly Dictionary<Type, Form> hidePool = new();
        private static readonly Dictionary<Type, Form> pool = new();
        static FormsPool()
        {
            var formTypes = typeof(FormsPool).Assembly.GetTypes()
                .Where(t => t.IsSubclassOf(typeof(Form)))
                .Where(t => t.GetCustomAttributes(typeof(PooledForm), false).Any());

            foreach (var formType in formTypes)
            {
                var attr = (PooledForm)formType.GetCustomAttributes(typeof(PooledForm), false).First();
                Type key = attr.Key;

                if (!hidePool.ContainsKey(key))
                {
                    var instance = (Form)Activator.CreateInstance(formType);
                    Add(key, instance);
                }
            }
        }

        public static Form Get(Type key)
        {
            if (hidePool.TryGetValue(key, out Form form))
            {
                return form;
            }
            else
            {
                var instance = (Form)Activator.CreateInstance(key);

                Add(key, instance);
                return instance;
            }
        }

        public static void Add(Type key, Form form)
        {
            hidePool.Add(key, form);

            form.FormClosed += (s, e) => FormClosed(key);
        }

        private static void FormClosed(Type key)
        {
            pool.Remove(key);

            if (pool.Count == 0)
            {
                Application.Exit();
            }
        }

        public static void ShowPool(this Form form)
        {
            form.Show();

            var type = form.GetType();

            hidePool.Remove(type);
            pool.Add(type, form);
        }

        public static void ClosePool(this Form form, bool fullClose = false)
        {
            if (fullClose)
            {
                form.Close();
            }
            else
            {
                form.Hide();
            }

            var type = form.GetType();

            hidePool.Add(type, form);
            pool.Remove(type);
        }
    }
}
