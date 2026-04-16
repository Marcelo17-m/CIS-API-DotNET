namespace CIS.Application.DTOs
{
    /// <summary>
    /// Query parameters for paginated topic listing.
    /// </summary>
    public class TopicPagedRequest
    {
        public int Page { get; set; } = 0;
        public int Size { get; set; } = 10;
        public string Sort { get; set; } = "createdAt";
    }

}