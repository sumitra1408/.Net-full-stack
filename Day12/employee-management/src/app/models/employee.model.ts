export interface Employee {
  id: number;
  name: string;
  email: string;
  designation: string;
  department: string;
}

export interface Task {
  id: number;
  title: string;
  status: 'Pending' | 'In Progress' | 'Completed';
}