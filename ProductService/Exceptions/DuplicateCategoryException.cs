namespace ProductService.Exceptions
{
    public class DuplicateCategoryException : Exception
    {
        public DuplicateCategoryException() { }
        public DuplicateCategoryException(string message) : base(message) { }
    }
}
