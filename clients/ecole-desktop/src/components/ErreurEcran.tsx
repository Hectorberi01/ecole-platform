import { Component, type ReactNode } from 'react';
import { estErreurReseau } from '../api/http/reseau';
import { Erreur } from './ui';

/** Empêche une erreur d'écran de faire tomber toute la coque. */
export class ErreurEcran extends Component<{ children: ReactNode; cle: string }, { erreur: Error | null; cle: string }> {
  state = { erreur: null as Error | null, cle: this.props.cle };

  static getDerivedStateFromError(erreur: Error) {
    return { erreur };
  }

  static getDerivedStateFromProps(props: { cle: string }, state: { erreur: Error | null; cle: string }) {
    return props.cle !== state.cle ? { erreur: null, cle: props.cle } : null;
  }

  render() {
    return this.state.erreur ? (
      <Erreur message={this.state.erreur.message} horsLigne={estErreurReseau(this.state.erreur)} reessayer={() => this.setState({ erreur: null })} />
    ) : (
      this.props.children
    );
  }
}
