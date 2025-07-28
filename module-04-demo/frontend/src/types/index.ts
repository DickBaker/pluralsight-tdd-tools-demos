export interface BlogPost {
  id: number;
  title: string;
  body: string;
}

export interface Comment {
  id: number;
  postId: number;
  author: string;
  content: string;
  createdAt: string;
}

export interface ApiError {
  message: string;
  status?: number;
}