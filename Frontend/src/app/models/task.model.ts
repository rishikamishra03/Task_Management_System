export interface Task {
  id: number;
  title: string;
  description: string;
  isCompleted: boolean;
  dueDate?: Date;
}

export interface CreateTaskDto {
  title: string;
  description: string;
  dueDate?: Date;
}
