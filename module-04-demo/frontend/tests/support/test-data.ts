export interface BlogPostData {
  title: string;
  body: string;
}

export interface CommentData {
  author: string;
  content: string;
}

export class TestDataFactory {
  private static readonly SAMPLE_TITLES = [
    'Getting Started with React',
    'Advanced TypeScript Tips',
    'Building Modern Web Applications',
    'Test-Driven Development Guide',
    'JavaScript Best Practices',
    'Understanding Async Programming'
  ];

  private static readonly SAMPLE_BODIES = [
    'React is a powerful library for building user interfaces. In this post, we explore the fundamentals of React development and how to create dynamic, interactive applications.',
    'TypeScript provides excellent type safety for JavaScript applications. Learn about advanced features that can improve your code quality and development experience.',
    'Modern web development involves many tools and frameworks. This guide covers the essential technologies and patterns for building scalable applications.',
    'Test-driven development is a methodology that can significantly improve code quality. We discuss the benefits and practical implementation strategies.',
    'Writing clean, maintainable JavaScript requires following established patterns and conventions. This post covers the most important best practices.',
    'Asynchronous programming is crucial for modern web applications. Learn about promises, async/await, and error handling strategies.'
  ];

  private static readonly SAMPLE_AUTHORS = [
    'Alice Johnson',
    'Bob Smith',
    'Charlie Brown',
    'Diana Wilson',
    'Eve Davis',
    'Frank Miller'
  ];

  private static readonly SAMPLE_COMMENTS = [
    'Great post! Very informative.',
    'Thanks for sharing this knowledge.',
    'This helped me solve my problem.',
    'Excellent explanation of the concepts.',
    'Looking forward to more content like this.',
    'Well written and easy to understand.',
    'Could you elaborate on this point?',
    'This is exactly what I was looking for.',
    'Very helpful tutorial, thank you!',
    'Clear and concise explanation.'
  ];

  static createBlogPost(title?: string, body?: string): BlogPostData {
    return {
      title: title ?? this.getRandomItem(this.SAMPLE_TITLES),
      body: body ?? this.getRandomItem(this.SAMPLE_BODIES)
    };
  }

  static createComment(author?: string, content?: string): CommentData {
    return {
      author: author ?? this.getRandomItem(this.SAMPLE_AUTHORS),
      content: content ?? this.getRandomItem(this.SAMPLE_COMMENTS)
    };
  }

  static createBlogPosts(count: number): BlogPostData[] {
    return Array.from({ length: count }, (_, index) => 
      this.createBlogPost(`${this.SAMPLE_TITLES[index % this.SAMPLE_TITLES.length]} ${index + 1}`)
    );
  }

  static createComments(count: number): CommentData[] {
    return Array.from({ length: count }, () => this.createComment());
  }

  static createRealisticBlogPost(): BlogPostData {
    const titleIndex = Math.floor(Math.random() * this.SAMPLE_TITLES.length);
    return {
      title: this.SAMPLE_TITLES[titleIndex],
      body: this.SAMPLE_BODIES[titleIndex]
    };
  }

  private static getRandomItem<T>(array: T[]): T {
    return array[Math.floor(Math.random() * array.length)];
  }
}