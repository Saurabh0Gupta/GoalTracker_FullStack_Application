using AutoMapper;
using GoalTracker.Core.DTOs.User;
using GoalTracker.Core.Entities;
using GoalTracker.Core.Exceptions;
using GoalTracker.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace GoalTracker.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;
        public UserService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UserService> logger) {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto> GetUserByIdAsync(Guid UserId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(UserId);

            if (user == null)
                 throw new NotFoundException("User not found");

             return _mapper.Map<UserDto>(user);
        }

        public async Task CompleteOnboardingAsync(Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null)
                throw new NotFoundException("User not found");

            user.IsOnboardingCompleted = true;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
