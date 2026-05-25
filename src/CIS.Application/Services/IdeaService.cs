using CIS.Application.DTOs;
using CIS.Application.Interfaces;
using CIS.Domain.Entities;
using CIS.Domain.Interfaces;

namespace CIS.Application.Services
{
    public class IdeaService : IIdeaService
    {
        #region Constructor
        private readonly IIdeaRepository _ideaRepo;
        private readonly IUserRepository _userRepo;

        public IdeaService(IIdeaRepository ideaRepo, IUserRepository userRepo)
        {
            _ideaRepo = ideaRepo;
            _userRepo = userRepo;
        }
        #endregion

        #region Query Logic

        /// <summary>
        /// Returns all active ideas mapped to DTOs.
        /// </summary>
        public async Task<IEnumerable<IdeaDto>> GetAllIdeasAsync()
        {
            var ideas = await _ideaRepo.GetAllActiveAsync();
            return ideas.Select(MapToDto);
        }

        /// <summary>
        /// Retrieves the most voted ideas across the platform or filtered by topic.
        /// Results are ranked by Net Score (Upvotes - Downvotes) in descending order,
        /// breaking ties by most recently created (CreatedAt) and then by ID.
        /// </summary>
        /// <param name="topicId">Optional topic identifier to filter results.</param>
        /// <returns>A collection of ideas ordered by popularity.</returns>
        public async Task<IEnumerable<IdeaDto>> GetMostVotedIdeasAsync(int? topicId = null)
        {
            var ideas = await _ideaRepo.GetAllActiveAsync();
            
            var query = ideas.Where(i => i.Active);
            
            if (topicId.HasValue)
            {
                query = query.Where(i => i.TopicId == topicId.Value);
            }

            return query
                .Select(MapToDto)
                .OrderByDescending(i => i.Score)
                .ThenByDescending(i => i.CreatedAt)
                .ThenByDescending(i => i.Id);
        }

        /// <summary>
        /// Returns a single idea by ID, or null if not found.
        /// </summary>
        /// <param name="id">Idea identifier.</param>
        /// <returns>IdeaDto if found, null otherwise.</returns>
        public async Task<IdeaDto?> GetIdeaByIdAsync(int id)
        {
            var idea = await _ideaRepo.GetByIdAsync(id);
            if (idea is null || !idea.Active) return null;
            return MapToDto(idea);
        }

        #endregion

        #region Command Logic

        /// <summary>
        /// Creates a new idea associated with the authenticated author.
        /// </summary>
        /// <param name="request">Idea creation payload.</param>
        /// <param name="authorId">Authenticated user ID from JWT.</param>
        /// <returns>The created idea as DTO.</returns>
        public async Task<IdeaDto> CreateIdeaAsync(IdeaRequest request, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user is null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var idea = new Idea
            {
                Title = request.Title,
                Description = request.Description,
                TopicId = request.TopicId,
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow,
                Votes = new List<Vote>()
            };

            await _ideaRepo.AddAsync(idea);

            return MapToDto(idea);
        }

        /// <summary>
        ///  Soft-deletes an idea by marking it as inactive. Only the author can delete their idea.
        ///  The record is NOT removed from the database
        /// </summary>
        /// <param name="id">Idea identifier.</param>
        /// <param name="userId">Authenticated user ID from JWT.</param>
        /// <returns>True if the idea was successfully deleted, false otherwise.</returns>
        public async Task<bool> DeleteIdeaAsync(int id, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user is null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var idea = await _ideaRepo.GetByIdAsync(id);
            if (idea is null || !idea.Active) return false;

            if (idea.AuthorId != user.Id)
                throw new UnauthorizedAccessException("You can only disable your own ideas.");

            idea.Active = false;
            await _ideaRepo.UpdateAsync(idea);
            return true;
        }

        public async Task<IdeaDto?> UpdateIdeaAsync(int id, UpdateIdeaRequest request, string login)
        {
            var user = await _userRepo.GetByLoginAsync(login);
            if (user is null)
                throw new KeyNotFoundException($"User '{login}' not found.");

            var idea = await _ideaRepo.GetByIdAsync(id);
            if (idea is null || !idea.Active) return null;

            if (idea.AuthorId != user.Id)
                throw new UnauthorizedAccessException("You can only update your own ideas.");

            if (request.Title is not null)
                idea.Title = request.Title;

            if (request.Description is not null)
                idea.Description = request.Description;

            if (request.TopicId is not null)
                idea.TopicId = request.TopicId.Value;

            await _ideaRepo.UpdateAsync(idea);
            return MapToDto(idea);
        }

        #endregion

        #region Mapping

        private static IdeaDto MapToDto(Idea idea)
        {
            return new IdeaDto
            {
                Id = idea.Id,
                Title = idea.Title,
                Description = idea.Description,
                TopicId = idea.TopicId,
                AuthorName = idea.Author?.Login ?? idea.AuthorId,
                VoteCount = idea.Votes?.Count ?? 0,
                Score = idea.Votes?.Sum(v => v.Value) ?? 0,
                CreatedAt = idea.CreatedAt
            };
        }

        #endregion

        
    }
}
