import { Component, ErrorInfo, ReactNode } from 'react';
import { Button } from 'primereact/button';

interface Props {
  children: ReactNode;
  fallback?: ReactNode;
}

interface State {
  hasError: boolean;
  error: Error | null;
  errorInfo: ErrorInfo | null;
}

export class ErrorBoundary extends Component<Props, State> {
  constructor(props: Props) {
    super(props);
    this.state = {
      hasError: false,
      error: null,
      errorInfo: null,
    };
  }

  static getDerivedStateFromError(error: Error): Partial<State> {
    return { hasError: true, error };
  }

  componentDidCatch(error: Error, errorInfo: ErrorInfo): void {
    this.setState({ errorInfo });

    // Log error to console in development
    if (import.meta.env.DEV) {
      console.error('ErrorBoundary caught an error:', error);
      console.error('Component stack:', errorInfo.componentStack);
    }

    // TODO: Send error to logging service in production
    // Example: logErrorToService(error, errorInfo);
  }

  handleReset = (): void => {
    this.setState({
      hasError: false,
      error: null,
      errorInfo: null,
    });
  };

  handleReload = (): void => {
    window.location.reload();
  };

  render(): ReactNode {
    if (this.state.hasError) {
      if (this.props.fallback) {
        return this.props.fallback;
      }

      return (
        <div className="flex flex-column align-items-center justify-content-center min-h-screen p-4">
          <div className="surface-card p-6 border-round shadow-2 text-center max-w-30rem">
            <i className="pi pi-exclamation-triangle text-6xl text-orange-500 mb-4"></i>
            <h1 className="text-2xl font-bold mb-3 text-900">Something went wrong</h1>
            <p className="text-600 mb-4">
              An unexpected error occurred. Please try again or reload the page.
            </p>

            {import.meta.env.DEV && this.state.error && (
              <div className="text-left mb-4 p-3 bg-gray-100 border-round overflow-auto">
                <p className="font-bold text-red-600 mb-2">{this.state.error.message}</p>
                {this.state.errorInfo && (
                  <pre className="text-xs text-gray-600 white-space-pre-wrap">
                    {this.state.errorInfo.componentStack}
                  </pre>
                )}
              </div>
            )}

            <div className="flex gap-2 justify-content-center">
              <Button
                label="Try Again"
                icon="pi pi-refresh"
                onClick={this.handleReset}
                outlined
              />
              <Button
                label="Reload Page"
                icon="pi pi-sync"
                onClick={this.handleReload}
              />
            </div>
          </div>
        </div>
      );
    }

    return this.props.children;
  }
}
