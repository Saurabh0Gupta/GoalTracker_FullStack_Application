import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { GoalService } from '../../service/goal.service';
import { ToastService } from '../../service/toast.service';

interface CalendarDay {
  date: Date | null;
  activity: any;
  isPadding: boolean;
  isToday?: boolean;
  isFuture?: boolean;
}

@Component({
  selector: 'app-overall-stats',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './overall-stats.component.html',
  styleUrl: './overall-stats.component.css'
})
export class OverallStatsComponent implements OnInit {
  loading = true;
  stats: any = null;

  currentMonth: Date;
  calendarDays: CalendarDay[] = [];
  weekDays = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];

  sortBy: 'bestStreak' | 'averageRating' | 'completionRate' = 'bestStreak';

  constructor(
    private router: Router,
    private goalService: GoalService,
    private toastService: ToastService
  ) {
    const now = new Date();
    this.currentMonth = new Date(now.getFullYear(), now.getMonth(), 1);
  }

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.loading = true;
    this.goalService.getOverallStats().subscribe({
      next: (data) => {
        this.stats = data;
        this.buildCalendar();
        this.loading = false;
      },
      error: () => {
        this.toastService.error('Failed to load overall statistics.');
        this.loading = false;
      }
    });
  }

  buildCalendar(): void {
    if (!this.stats) return;

    const year = this.currentMonth.getFullYear();
    const month = this.currentMonth.getMonth();
    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    this.calendarDays = [];

    // Padding for days before the 1st
    for (let i = 0; i < firstDay.getDay(); i++) {
      this.calendarDays.push({ date: null, activity: null, isPadding: true });
    }

    for (let d = 1; d <= lastDay.getDate(); d++) {
      const date = new Date(year, month, d);
      const dateStr = this.toLocalDateStr(date);
      const activity = this.stats.activityByDate?.find((a: any) =>
        this.toLocalDateStr(new Date(a.date)) === dateStr
      ) ?? null;

      this.calendarDays.push({
        date,
        activity,
        isPadding: false,
        isToday: date.getTime() === today.getTime(),
        isFuture: date > today
      });
    }
  }

  private toLocalDateStr(date: Date): string {
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }

  prevMonth(): void {
    this.currentMonth = new Date(
      this.currentMonth.getFullYear(),
      this.currentMonth.getMonth() - 1,
      1
    );
    this.buildCalendar();
  }

  nextMonth(): void {
    if (!this.canGoNext) return;
    this.currentMonth = new Date(
      this.currentMonth.getFullYear(),
      this.currentMonth.getMonth() + 1,
      1
    );
    this.buildCalendar();
  }

  get canGoNext(): boolean {
    const now = new Date();
    const currentMonthStart = new Date(now.getFullYear(), now.getMonth(), 1);
    return this.currentMonth < currentMonthStart;
  }

  getDayColor(day: CalendarDay): string {
    if (day.isPadding || !day.date) return '';
    if (day.isFuture) return 'bg-gray-50 border border-dashed border-gray-200';
    if (!day.activity || day.activity.goalsRated === 0) return 'bg-gray-100 hover:bg-gray-200';

    const ratio = day.activity.goalsRated / (day.activity.totalGoals || 1);
    const avg = day.activity.averageRating;

    if (ratio >= 1) {
      if (avg >= 4.5) return 'bg-green-500 hover:bg-green-600';
      if (avg >= 3.5) return 'bg-green-400 hover:bg-green-500';
      if (avg >= 2.5) return 'bg-yellow-400 hover:bg-yellow-500';
      return 'bg-orange-400 hover:bg-orange-500';
    } else if (ratio >= 0.5) {
      return 'bg-indigo-300 hover:bg-indigo-400';
    }
    return 'bg-indigo-100 hover:bg-indigo-200';
  }

  getDayTextColor(day: CalendarDay): string {
    if (day.isPadding || !day.date) return '';
    if (day.isFuture) return 'text-gray-300';
    if (!day.activity || day.activity.goalsRated === 0) return 'text-gray-400';

    const ratio = day.activity.goalsRated / (day.activity.totalGoals || 1);
    const avg = day.activity.averageRating;

    if (ratio >= 1 && avg >= 2.5) return 'text-white';
    if (ratio >= 0.5) return 'text-indigo-800';
    return 'text-indigo-500';
  }

  getDayTooltip(day: CalendarDay): string {
    if (!day.date || day.isPadding) return '';
    const dateStr = day.date.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
    if (day.isFuture) return dateStr;
    if (!day.activity || day.activity.goalsRated === 0) return `${dateStr}: No activity`;
    return `${dateStr}: ${day.activity.goalsRated}/${day.activity.totalGoals} goals rated · Avg ${day.activity.averageRating}★`;
  }

  get sortedPerformances(): any[] {
    if (!this.stats?.goalPerformances) return [];
    return [...this.stats.goalPerformances].sort((a, b) => b[this.sortBy] - a[this.sortBy]);
  }

  get last7DaysActivity(): any[] {
    if (!this.stats?.activityByDate) return [];
    return this.stats.activityByDate.slice(-7);
  }

  getWeekBarColor(day: any): string {
    if (!day.goalsRated) return 'bg-gray-200';
    const avg = day.averageRating;
    if (avg >= 4.5) return 'bg-green-500';
    if (avg >= 3.5) return 'bg-indigo-500';
    if (avg >= 2.5) return 'bg-yellow-400';
    return 'bg-orange-400';
  }

  getWeekBarHeightPct(day: any): number {
    if (!day.goalsRated || !day.totalGoals) return 0;
    return Math.round((day.goalsRated / day.totalGoals) * 100);
  }

  getRatingStars(rating: number): string {
    return '★'.repeat(Math.round(rating)) + '☆'.repeat(5 - Math.round(rating));
  }

  getRatingColor(rating: number): string {
    if (rating >= 4.5) return 'text-green-600';
    if (rating >= 3.5) return 'text-indigo-600';
    if (rating >= 2.5) return 'text-yellow-500';
    if (rating >= 1.5) return 'text-orange-500';
    return 'text-red-500';
  }

  getStreakEmoji(streak: number): string {
    if (streak === 0) return '';
    if (streak < 7) return '🔥';
    if (streak < 30) return '🔥🔥';
    return '🔥🔥🔥';
  }

  get topStreakGoal(): any {
    if (!this.stats?.goalPerformances?.length) return null;
    return [...this.stats.goalPerformances].sort((a, b) => b.bestStreak - a.bestStreak)[0];
  }

  get topRatedGoal(): any {
    if (!this.stats?.goalPerformances?.length) return null;
    return [...this.stats.goalPerformances].sort((a, b) => b.averageRating - a.averageRating)[0];
  }

  get currentMonthLabel(): string {
    return this.currentMonth.toLocaleDateString('en-US', { month: 'long', year: 'numeric' });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}
