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
        private readonly IUserRepository _userRepo;

        public TopicService(ITopicRepository topicRepo, IUserRepository userRepo)
        {
            _topicRepo = topicRepo;
            _userRepo = userRepo;
        }
        #endregion

        #region Command Logic

        /// <summary>
        /// Creates a new topic associated with an authenticated author.
        /// </summary>
        /// <param name="request">Topic data payload.</param>
        /// <param name="login">Authenticated user login from JWT.</param>
        /// <returns>The created topic response DTO.</returns>
        public async Task<TopicResponse> CreateTopicAsync(TopicRequest request, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user == null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var topic = new Topic
            {
                Title = request.Title,
                Description = request.Description ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                AuthorId = user.Id,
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

        /// <summary>
        /// Updates an existing topic (title and/or description). Only the author can update.
        /// </summary>
        /// <param name="id">Topic ID.</param>
        /// <param name="request">Updated topic data (title required, description optional).</param>
        /// <param name="login">Authenticated user login from JWT.</param>
        /// <returns>Updated TopicResponse, or null if not found/inactive.</returns>
        public async Task<TopicResponse?> UpdateTopicAsync(int id, TopicRequest request, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user == null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var topic = await _topicRepo.GetByIdAsync(id);
            if (topic == null || !topic.Active)
                return null;

            if (topic.AuthorId != user.Id)
                throw new UnauthorizedAccessException("You are not the author of this topic");

            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("ECIS-TOPIC-001: Title is required");
            if (request.Title.Length > 100)
                throw new ArgumentException("ECIS-TOPIC-002: Title exceeds max length");
            if (request.Description != null && request.Description.Length > 500)
                throw new ArgumentException("ECIS-TOPIC-003: Description exceeds max length");

            topic.Title = request.Title;
            topic.Description = request.Description ?? string.Empty;

            await _topicRepo.UpdateAsync(topic);

            return new TopicResponse
            {
                Id = topic.Id,
                Title = topic.Title,
                Description = topic.Description,
                CreatedAt = topic.CreatedAt,
                AuthorId = topic.AuthorId
            };
        }

        /// <summary>
        /// Soft deletes a topic (sets Active = false). Only the author can delete.
        /// </summary>
        /// <param name="id">Topic ID.</param>
        /// <param name="login">Authenticated user login from JWT.</param>
        /// <returns>True if deleted, false if not found/inactive.</returns>
        public async Task<bool> DeleteTopicAsync(int id, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user == null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var topic = await _topicRepo.GetByIdAsync(id);
            if (topic == null || !topic.Active)
                return false;

            if (topic.AuthorId != user.Id)
                throw new UnauthorizedAccessException("You are not the author of this topic");

            topic.Active = false;
            await _topicRepo.UpdateAsync(topic);
            return true;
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

        #region Ranking Logic

        /// <summary>
        /// Retrieves the top topics based on the number of associated ideas.
        /// Results are ranked by idea count in descending order.
        /// </summary>
        /// <param name="limit">Maximum number of topics to return.</param>
        /// <returns>A collection of topics ranked by popularity.</returns>
        public async Task<IEnumerable<TopicRankingDto>> GetTopTopicsAsync(int limit)
        {
            var topics = await _topicRepo.GetTopActiveByIdeaCountAsync(limit);

            return topics.Select(t => new TopicRankingDto
            {
                Id = t.Id,
                Title = t.Title,
                IdeaCount = t.Ideas?.Count ?? 0
            });
        }

        #endregion
    }
}