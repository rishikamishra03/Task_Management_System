import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TaskService } from '../../services/task.service';
import { Task } from '../../models/task.model';
import { TaskCardComponent } from '../task-card/task-card.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, TaskCardComponent],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  tasks: Task[] = [];
  filter: 'all' | 'pending' | 'completed' = 'all';

  constructor(
    private taskService: TaskService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.taskService.refresh$.subscribe(() => {
      this.loadTasks();
    });
  }

  loadTasks() {
    this.taskService.getTasks().subscribe({
      next: (tasks) => this.tasks = tasks,
      error: (err) => console.error('Error loading tasks:', err)
    });
  }

  get filteredTasks() {
    if (this.filter === 'pending') return this.tasks.filter(t => !t.isCompleted);
    if (this.filter === 'completed') return this.tasks.filter(t => t.isCompleted);
    return this.tasks;
  }

  get totalTasks() { return this.tasks.length; }
  get completedTasks() { return this.tasks.filter(t => t.isCompleted).length; }
  get pendingTasks() { return this.tasks.filter(t => !t.isCompleted).length; }

  setFilter(filter: 'all' | 'pending' | 'completed') {
    this.filter = filter;
  }

  onToggleTask(task: Task) {
    const updatedTask = { ...task, isCompleted: !task.isCompleted };
    this.taskService.updateTask(task.id, updatedTask).subscribe({
      next: () => this.loadTasks(),
      error: (err) => console.error('Error toggling task:', err)
    });
  }

  onEditTask(task: Task) {
    this.router.navigate(['/tasks', 'edit', task.id]);
  }

  onDeleteTask(task: Task) {
    if (confirm('Are you sure you want to delete this task?')) {
      this.taskService.deleteTask(task.id).subscribe({
        next: () => this.loadTasks(),
        error: (err) => console.error('Error deleting task:', err)
      });
    }
  }
}
