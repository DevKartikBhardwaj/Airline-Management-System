
using Shared.Dto;

namespace Shared.Results
{
    public class Result<T>where T:class
    {
        public T Data { get; set; }
        public List<T>? DataList { get; set; }
        public Guid Id { get; set; }
        public bool HasError { get; set; } =false;
        public string? ErrorMessage { get; set; }
    }
}
