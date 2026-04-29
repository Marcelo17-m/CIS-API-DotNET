using CIS.Application.DTOs;

namespace CIS.Application.Interfaces
{
    public interface ITopicService
    {
        Task<TopicDto?> GetTopicExampleAsync(int id);
        Task<TopicResponse> CreateTopicAsync(TopicRequest request, string authorId);
        Task<TopicPagedResponse> GetTopicsAsync(TopicPagedRequest request);
        Task<IEnumerable<TopicRankingDto>> GetTopTopicsAsync(int limit);
        Task<TopicResponse?> UpdateTopicAsync(int id, TopicRequest request, string login);
        Task<bool> DeleteTopicAsync(int id, string login);
    }
}