namespace DeluxeAuto.Models
{
    public class OperationResult
    {
        public List<string> Errors { get; } = new();
        public bool Succeeded => Errors.Count == 0;

        public static OperationResult Success() => new();

        public static OperationResult Fail(params string[] errors)
        {
            var result = new OperationResult();
            result.Errors.AddRange(errors);
            return result;
        }

        public OperationResult Merge(OperationResult other)
        {
            Errors.AddRange(other.Errors);
            return this;
        }
    }
}
