#!/bin/bash

set -e  # Exit on any error

echo "🐳 Starting E2E tests with Docker..."

# Navigate to project root (where docker-compose.yml is)
cd "$(dirname "$0")/../.."

echo "📦 Building and starting services..."
docker-compose down --remove-orphans
docker-compose up -d --build

echo "⏳ Waiting for services to be healthy..."

# Function to wait for service health
wait_for_service() {
    local service=$1
    local max_attempts=20
    local attempt=1

    echo "Waiting for $service to be healthy..."
    while [ $attempt -le $max_attempts ]; do
        local status=$(docker-compose ps --format "table {{.Service}}\t{{.Status}}" | grep "$service" | awk '{print $2}')
        if [[ "$status" == *"healthy"* ]]; then
            echo "✅ $service is healthy"
            return 0
        fi
        echo "⏳ Attempt $attempt/$max_attempts - $service status: $status"
        sleep 10
        ((attempt++))
    done

    echo "❌ $service failed to become healthy after $((max_attempts * 10)) seconds"
    echo "📋 Service logs:"
    docker-compose logs $service
    return 1
}

# Wait for services in dependency order
wait_for_service "blogapi"
wait_for_service "commentapi"
wait_for_service "blog-ui"

echo "🎯 All services healthy! Running E2E tests..."

# Navigate back to frontend directory and run tests
cd frontend
npm run test:e2e:docker

echo "🧹 Cleaning up..."
cd ..
docker-compose down

echo "✅ E2E tests completed!"