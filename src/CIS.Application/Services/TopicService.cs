using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class TopicService : ITopicService
    {
        #region Constructor
        private readonly ITopicRepository _topicRepo;

        public TopicService(ITopicRepository topicRepo)
        {
            _topicRepo = topicRepo;
        }
        #endregion

        #region Command Logic

        /// <summary>
        /// Creates a new topic associated with an authenticated author.
        /// </summary>
        /// <param name="request">Topic data payload.</param>
        /// <param name="authorId">Authenticated user ID from JWT.</param>
        /// <returns>The created topic response DTO.</returns>
        public async Task<TopicResponse> CreateTopicAsync(TopicRequest request, string authorId)
        {
            var topic = new Topic
            {
                Title = request.Title,
                Description = request.Description ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                AuthorId = authorId,
                Active = true
            };

            await _topicRepo.AddAsync(topic);

            return new TopicResponse
            {
                Id = topic.Id,
                Title = topic.Title,
                Description = topic.Description,
                CreatedAt = topic.CreatedAt,
                AuthorId = topic.AuthorId
            };
        }

        #endregion
        
        #region Query Logic

        /// <summary>
        /// Retrieves a topic by its ID (only if active).
        /// </summary>
        /// <param name="id">Topic ID.</param>
        /// <returns>Topic DTO if found and active, otherwise null.</returns>
        public async Task<TopicDto?> GetTopicExampleAsync(int id)
        {
            var topic = await _topicRepo.GetByIdAsync(id);

            if (topic == null || !topic.Active)
                return null;

            return new TopicDto
            {
                Id = topic.Id,
                Title = topic.Title,
                Description = topic.Description,
                CreatedAt = topic.CreatedAt
            };
        }

        /// <summary>
        /// Retrieves a paginated and sorted list of active topics.
        /// </summary>
        /// <param name="request">Pagination and sorting parameters.</param>
        /// <returns>Paged response with metadata.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when page or size are negative — ECIS-TOPIC-003.
        /// </exception>
        public async Task<TopicPagedResponse> GetTopicsAsync(TopicPagedRequest request)
        {
            if (request.Page < 0 || request.Size <= 0)
                throw new ArgumentException("ECIS-TOPIC-003: Invalid pagination parameters.");

            var (items, total) = await _topicRepo.GetPagedAsync(request.Page, request.Size, request.Sort);

            var content = items.Select(t => new TopicResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                AuthorId = t.AuthorId
            });

            return new TopicPagedResponse
            {
                Content = content,
                Page = request.Page,
                Size = request.Size,
                TotalElements = total,
                TotalPages = (int)Math.Ceiling((double)total / request.Size),
                Last = (request.Page + 1) * request.Size >= total
            };
        }

        #endregion
    }
}