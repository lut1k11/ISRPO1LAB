namespace NewTech.FormsUtil
{
    internal class PooledForm : Attribute
    {
        public Type Key { get; }

        public PooledForm(Type key)
        {
            Key = key;
        }
    }
}
