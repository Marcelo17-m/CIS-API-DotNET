namespace CIS.Application.DTOs
{
    public class TopicPagedResponse
    {
        public IEnumerable<TopicResponse> Content { get; set; } = [];
        public int Page { get; set; }
        public int Size { get; set; }
        public int TotalElements { get; set; }
        public int TotalPages { get; set; }
        public bool Last { get; set; }
    }
}