export interface Goal {
    id: number;
    title: string;
    description?: string;
    createdAt: string;
    updatedAt?: string;
  }
  
  export interface GoalWithStreak extends Goal {
    currentStreak: number;
    bestStreak: number;
    lastCompletedDate?: string;
    isCompletedToday: boolean;
    needsRating: boolean;
  }
  
  export interface CreateGoalDto {
    title: string;
    description?: string;
  }
  
  export interface UpdateGoalDto {
    title: string;
    description?: string;
  }

  export interface DailyActivity {
    date: string;
    goalsRated: number;
    totalGoals: number;
    averageRating: number;
  }

  export interface GoalPerformance {
    goalId: string;
    title: string;
    bestStreak: number;
    currentStreak: number;
    averageRating: number;
    completionRate: number;
    totalDaysLogged: number;
  }

  export interface OverallStats {
    totalGoals: number;
    overallBestStreak: number;
    totalUniqueDaysActive: number;
    overallAverageRating: number;
    todayRatedCount: number;
    todayTotalGoals: number;
    activityByDate: DailyActivity[];
    goalPerformances: GoalPerformance[];
  }