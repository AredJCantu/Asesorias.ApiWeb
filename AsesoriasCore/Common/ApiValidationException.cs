namespace AsesoriasCore.Common
{
    public class ApiValidationException : Exception
    {
        public ApiValidationException(List<string> errores)
            : base(string.Join(Environment.NewLine, errores))
        {
            Errores.AddRange(errores);
        }

        public ApiValidationException(string error)
            : this(new List<string> { error })
        {
        }

        public List<string> Errores { get; } = new();
    }
}
