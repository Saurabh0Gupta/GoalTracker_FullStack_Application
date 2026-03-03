using AutoMapper;
using GoalTracker.Core.DTOs.DailyGoalLog;
using GoalTracker.Core.Entities;
using GoalTracker.Core.Interfaces;
using GoalTracker.Core.Exceptions;

namespace GoalTracker.Core.Services
{
    public class DailyGoalLogService : IDailyGoalLog
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IStreakCalculator _streakCalculator;

        public DailyGoalLogService(IUnitOfWork unitOfWork, IMapper mapper, IStreakCalculator streakCalculator)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _streakCalculator = streakCalculator;
        }

        public async Task<DailyGoalLogDto> CreateAsync(CreateDailyGoalLogDto dailyGoalLog)
        {
            if (dailyGoalLog == null)
                throw new ValidationException("Invalid input");

            var dailyGoalLogMap = _mapper.Map<DailyGoalLog>(dailyGoalLog);
            dailyGoalLogMap.Date = DateTime.UtcNow.Date;
            await _unitOfWork.DailyGoalLogs.AddAsync(dailyGoalLogMap);
            await _unitOfWork.SaveChangesAsync();

            var goal = await _unitOfWork.Goals.GetByIdAsync(dailyGoalLogMap.GoalId);
            if (goal != null)
                await _streakCalculator.UpdateStreakAfterRatingAsync(goal, dailyGoalLogMap.Date);

            return _mapper.Map<DailyGoalLogDto>(dailyGoalLogMap);
        }

        public async Task<DailyGoalLogDto> UpdateAsync(UpdateDailyGoalLogDto dailyGoalLog)
        {
            if (dailyGoalLog == null)
                throw new InvalidDataException("Enter valid input");

            var dailyGoalLogMap = _mapper.Map<DailyGoalLog>(dailyGoalLog);
            await _unitOfWork.DailyGoalLogs.UpdateAsync(dailyGoalLogMap);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<DailyGoalLogDto>(dailyGoalLogMap);
        }

        //public async Task Remove(Guid id)
        //{
        //    if (id == null)
        //        throw new ValidationException("Invalid input");

        //    var dailyGoalLog = await _unitOfWork.DailyGoalLogs.FirstOrDefaultAsync(x => x.Id == id);

        //    if (dailyGoalLog == null)
        //        throw new NotFoundException("Goal not found");

        //    dailyGoalLog.

        //    await _unitOfWork.SaveChangesAsync();
        //}
    }
}
