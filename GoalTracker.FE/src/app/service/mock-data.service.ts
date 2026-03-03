import { Injectable } from '@angular/core';
import { GoalWithStreak } from '../core/models/goal.model';
// import { DailyLog } from '../models/daily-log.model';

@Injectable({
  providedIn: 'root'
})
export class MockDataService {
  private goals: GoalWithStreak[] = [
    {
      id: 1,
      title: 'Exercise',
      description: '30 minutes workout',
      currentStreak: 12,
      bestStreak: 15,
      lastCompletedDate: new Date(Date.now() - 86400000).toISOString(), // Yesterday
      isCompletedToday: false,
      needsRating: true,
      createdAt: '2024-12-01T00:00:00Z',
      updatedAt: new Date().toISOString()
    },
    {
      id: 2,
      title: 'Read 20 pages',
      description: 'Any book',
      currentStreak: 5,
      bestStreak: 21,
      lastCompletedDate: new Date().toISOString(),
      isCompletedToday: true,
      needsRating: false,
      createdAt: '2024-12-05T00:00:00Z',
      updatedAt: new Date().toISOString()
    },
    {
      id: 3,
      title: 'Drink 8 glasses water',
      description: 'Stay hydrated',
      currentStreak: 3,
      bestStreak: 8,
      lastCompletedDate: new Date(Date.now() - 86400000).toISOString(),
      isCompletedToday: false,
      needsRating: true,
      createdAt: '2024-12-10T00:00:00Z',
      updatedAt: new Date().toISOString()
    },
    {
      id: 4,
      title: 'Meditate 10 minutes',
      description: 'Morning mindfulness',
      currentStreak: 0,
      bestStreak: 7,
      lastCompletedDate: new Date(Date.now() - 3 * 86400000).toISOString(), // 3 days ago
      isCompletedToday: false,
      needsRating: true,
      createdAt: '2024-11-20T00:00:00Z',
      updatedAt: new Date().toISOString()
    },
    {
      id: 5,
      title: 'Journal',
      description: 'Daily reflection',
      currentStreak: 18,
      bestStreak: 18,
      lastCompletedDate: new Date().toISOString(),
      isCompletedToday: true,
      needsRating: false,
      createdAt: '2024-11-15T00:00:00Z',
      updatedAt: new Date().toISOString()
    }
  ];

  // private dailyLogs: DailyLog[] = [
  //   {
  //     id: 1,
  //     goalId: 2,
  //     goalTitle: 'Read 20 pages',
  //     date: new Date().toISOString(),
  //     rating: 3,
  //     notes: 'Only 10 pages, got busy',
  //     createdAt: new Date().toISOString()
  //   },
  //   {
  //     id: 2,
  //     goalId: 5,
  //     goalTitle: 'Journal',
  //     date: new Date().toISOString(),
  //     rating: 5,
  //     notes: 'Great reflection session',
  //     createdAt: new Date().toISOString()
  //   },
  //   {
  //     id: 3,
  //     goalId: 1,
  //     goalTitle: 'Exercise',
  //     date: new Date(Date.now() - 86400000).toISOString(),
  //     rating: 5,
  //     notes: 'Best gym session this week!',
  //     createdAt: new Date(Date.now() - 86400000).toISOString()
  //   },
  //   {
  //     id: 4,
  //     goalId: 1,
  //     goalTitle: 'Exercise',
  //     date: new Date(Date.now() - 2 * 86400000).toISOString(),
  //     rating: 4,
  //     notes: 'Good workout, felt strong',
  //     createdAt: new Date(Date.now() - 2 * 86400000).toISOString()
  //   }
  // ];

  getGoals(): GoalWithStreak[] {
    return [...this.goals];
  }

  getGoalById(id: number): GoalWithStreak | undefined {
    return this.goals.find(g => g.id === id);
  }

  addGoal(goal: Partial<GoalWithStreak>): GoalWithStreak {
    const newGoal: GoalWithStreak = {
      id: Math.max(...this.goals.map(g => g.id), 0) + 1,
      title: goal.title || '',
      description: goal.description,
      currentStreak: 0,
      bestStreak: 0,
      isCompletedToday: false,
      needsRating: true,
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString()
    };
    this.goals.push(newGoal);
    return newGoal;
  }

  updateGoal(id: number, updates: Partial<GoalWithStreak>): GoalWithStreak | undefined {
    const index = this.goals.findIndex(g => g.id === id);
    if (index !== -1) {
      this.goals[index] = { ...this.goals[index], ...updates, updatedAt: new Date().toISOString() };
      return this.goals[index];
    }
    return undefined;
  }

  deleteGoal(id: number): boolean {
    const index = this.goals.findIndex(g => g.id === id);
    if (index !== -1) {
      this.goals.splice(index, 1);
      return true;
    }
    return false;
  }

  // getDailyLogs(): DailyLog[] {
  //   return [...this.dailyLogs];
  // }

  // getTodayLogs(): DailyLog[] {
  //   const today = new Date().toISOString().split('T')[0];
  //   return this.dailyLogs.filter(log => log.date.startsWith(today));
  // }

  // getLogsForGoal(goalId: number, days: number = 30): DailyLog[] {
  //   const startDate = new Date(Date.now() - days * 86400000);
  //   return this.dailyLogs
  //     .filter(log => log.goalId === goalId && new Date(log.date) >= startDate)
  //     .sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime());
  // }

  // addDailyLog(log: Partial<DailyLog>): DailyLog {
  //   const newLog: DailyLog = {
  //     id: Math.max(...this.dailyLogs.map(l => l.id), 0) + 1,
  //     goalId: log.goalId || 0,
  //     goalTitle: log.goalTitle || '',
  //     date: log.date || new Date().toISOString(),
  //     rating: log.rating || 0,
  //     notes: log.notes,
  //     createdAt: new Date().toISOString()
  //   };
  //   this.dailyLogs.push(newLog);

  //   // Update goal streak
  //   const goal = this.goals.find(g => g.id === newLog.goalId);
  //   if (goal) {
  //     goal.isCompletedToday = true;
  //     goal.needsRating = false;
  //     goal.lastCompletedDate = newLog.date;
  //     goal.currentStreak++;
  //     if (goal.currentStreak > goal.bestStreak) {
  //       goal.bestStreak = goal.currentStreak;
  //     }
  //   }

  //   return newLog;
  // }

  getGoalTemplates() {
    return [
      { icon: '📚', title: 'Read 30 min', description: 'Daily reading habit' },
      { icon: '🏃', title: 'Run 5K', description: 'Morning run' },
      { icon: '✍️', title: 'Write Journal', description: 'Daily reflection' },
      { icon: '💧', title: 'Drink 8 glasses', description: 'Stay hydrated' },
      { icon: '🎸', title: 'Music Practice', description: '30 minutes' },
      { icon: '💻', title: 'Code 1 hour', description: 'Learn & practice' },
      { icon: '🧘', title: 'Yoga 20 min', description: 'Morning stretch' },
      { icon: '📞', title: 'Call a friend', description: 'Stay connected' },
      { icon: '🌱', title: 'Garden 15 min', description: 'Tend plants' }
    ];
  }
}