namespace NewTech.TableEntity
{
    public abstract class TableEntity
    {
        public string? Error
        {
            get
            {
                return error;
            }

            set
            {
                error = value;
                HasError = true;
            }
        }

        private string? error;

        public bool HasError = false;
    }
}
