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