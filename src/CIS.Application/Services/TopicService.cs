using CIS.Application.DTOs;
using CIS.Application.Interfaces;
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

        public Task<TopicDto?> GetTopicExampleAsync(int id) => throw new NotImplementedException();
    }
}
