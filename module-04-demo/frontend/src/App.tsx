import { BrowserRouter, Routes, Route, useParams, useNavigate } from 'react-router-dom'
import BlogPostList from './components/BlogPostList'
import BlogPost from './components/BlogPost'
import './App.css'

function BlogPostView() {
  const { id } = useParams<{ id: string }>()
  const postId = id ? parseInt(id, 10) : null

  if (!postId || isNaN(postId)) {
    return (
      <div className="welcome-message" data-testid="welcome-message">
        <h2>Welcome to My Blog</h2>
        <p>Select a blog post from the list to start reading.</p>
      </div>
    )
  }

  return <BlogPost postId={postId} />
}

function BlogLayout() {
  const navigate = useNavigate()
  const { id } = useParams<{ id: string }>()
  const selectedPostId = id ? parseInt(id, 10) : null

  const handlePostSelect = (postId: number) => {
    navigate(`/posts/${postId}`)
  }

  return (
    <div className="app" data-testid="app">
      <header className="app-header">
        <h1>My Blog</h1>
        <p>Exploring ideas, one post at a time</p>
      </header>

      <main className="app-main">
        <div className="app-layout">
          <aside className="sidebar" data-testid="sidebar">
            <BlogPostList
              onPostSelect={handlePostSelect}
              selectedPostId={selectedPostId}
            />
          </aside>

          <section className="content-area" data-testid="content-area">
            <Routes>
              <Route path="/" element={
                <div className="welcome-message" data-testid="welcome-message">
                  <h2>Welcome to My Blog</h2>
                  <p>Select a blog post from the list to start reading.</p>
                </div>
              } />
              <Route path="/posts/:id" element={<BlogPostView />} />
            </Routes>
          </section>
        </div>
      </main>

      <footer className="app-footer">
        <p>&copy; 2024 My Blog. Built with React & TypeScript.</p>
      </footer>
    </div>
  )
}

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/*" element={<BlogLayout />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App