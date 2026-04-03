using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class TopicService : ITopicService
    {
        private readonly ITopicRepository _topicRepo;

        public TopicService(ITopicRepository topicRepo)
        {
            _topicRepo = topicRepo;
        }

        public Task<TopicDto?> GetTopicExampleAsync(int id)
            => throw new NotImplementedException();

        public async Task<TopicResponse> CreateTopicAsync(TopicRequest request, int authorId)
        {
            
            var topic = new Topic
            {
                Title = request.Title,
                Description = request.Description ?? string.Empty,
                AuthorId = authorId,
                CreatedAt = DateTime.UtcNow
            };

            await _topicRepo.AddAsync(topic);
            await _topicRepo.SaveChangesAsync();

            return new TopicResponse
            {
                Id = topic.Id,
                Title = topic.Title,
                Description = topic.Description,
                CreatedAt = topic.CreatedAt,
                AuthorId = topic.AuthorId
            };
        }
    }
}