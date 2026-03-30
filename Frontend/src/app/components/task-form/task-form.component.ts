import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TaskService } from '../../services/task.service';
import { CreateTaskDto } from '../../models/task.model';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-form.component.html',
  styleUrl: './task-form.component.css'
})
export class TaskFormComponent implements OnInit {
  taskForm!: FormGroup;
  isEditMode = false;
  taskId?: number;
  error?: string;

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private taskService: TaskService
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.taskId = idParam ? Number(idParam) : undefined;
    this.isEditMode = !!this.taskId;
    this.initForm();

    if (this.isEditMode && this.taskId) {
      this.taskService.getTask(this.taskId).subscribe({
        next: (task) => {
          this.taskForm.patchValue({
            title: task.title,
            description: task.description,
            dueDate: task.dueDate ? new Date(task.dueDate).toISOString().split('T')[0] : ''
          });
        },
        error: (err: any) => this.error = 'Failed to load task details'
      });
    }
  }

  private initForm() {
    this.taskForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(100)]],
      description: [''],
      dueDate: ['']
    });
  }

  onSubmit() {
    if (this.taskForm.valid) {
      const formValue = { ...this.taskForm.value };
      if (!formValue.dueDate) {
        formValue.dueDate = null;
      }

      if (this.isEditMode && this.taskId) {
        this.taskService.updateTask(this.taskId, { id: this.taskId, ...formValue, isCompleted: false }).subscribe({
          next: () => {
            this.taskService.triggerRefresh();
            this.router.navigate(['/tasks']);
          },
          error: (err: any) => this.error = 'Failed to update task. Please check your connection.'
        });
      } else {
        this.taskService.createTask(formValue as CreateTaskDto).subscribe({
          next: () => {
            this.taskService.triggerRefresh();
            this.router.navigate(['/tasks']);
          },
          error: (err: any) => this.error = 'Failed to create task. Please check your connection.'
        });
      }
    }
  }

  onClose() {
    this.router.navigate(['/tasks']);
  }
}
