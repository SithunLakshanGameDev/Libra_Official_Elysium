import { Component } from 'react';
import type { ErrorInfo, ReactNode } from 'react';

import { ResultState } from './ResultState';

interface ModuleBoundaryProps {
  /** Names the module in the fallback, e.g. "Your Support". */
  name: string;
  children: ReactNode;
}

interface ModuleBoundaryState {
  failed: boolean;
}

/**
 * Lets one dashboard module fail without taking the page with it. Public
 * modules (Situation Brief) and private ones (Your Support) get separate
 * boundaries so a private-data failure never hides public safety information.
 */
export class ModuleBoundary extends Component<
  ModuleBoundaryProps,
  ModuleBoundaryState
> {
  public state: ModuleBoundaryState = { failed: false };

  public static getDerivedStateFromError(): ModuleBoundaryState {
    return { failed: true };
  }

  public componentDidCatch(error: Error, info: ErrorInfo) {
    // Replace with the approved client logging channel when one exists.
    console.error(`Module "${this.props.name}" failed`, error, info);
  }

  public render() {
    if (this.state.failed) {
      return (
        <ResultState
          kind="error"
          title={`${this.props.name} is unavailable`}
          message="The rest of the page is unaffected. Reload to try again."
        />
      );
    }

    return this.props.children;
  }
}
