using AutoMapper;
using GoalTracker.Core.DTOs.Auth;
using GoalTracker.Core.Entities;
using GoalTracker.Core.Exceptions;
using GoalTracker.Core.Helper;
using GoalTracker.Core.Interfaces;

namespace GoalTracker.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;

        public AuthService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                throw new ValidationException("Email is already registered");

            request.Password = PasswordHasher.HashPassword(request.Password);
            var user = _mapper.Map<User>(request);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var respone = _mapper.Map<AuthResponseDto>(user);
            return respone;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null)
                throw new UnauthorizedException("Invalid email or password");

            if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
                throw new UnauthorizedException("Invalid email or password");

            var authResponseDto = _mapper.Map<AuthResponseDto>(user);

            authResponseDto.AccessToken = _tokenService.GenerateAccessToken(user);
            authResponseDto.RefreshToken = _tokenService.GenerateRefreshToken();

            return authResponseDto;
        }
    }
}
