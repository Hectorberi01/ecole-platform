import type { ComponentType } from 'react';
import type { Eleve } from '../../demo/scolarite';
import { ArchiveEleve } from '../administratif';
import { NotesEleve } from '../evaluation';
import { BulletinsEleve } from '../evaluation/bulletinsExternes';
import { EcheancierEleve } from '../finance/echeancier';
import { AbsencesEleve } from '../vieScolaire';

/** Onglets de la fiche élève fournis par les autres modules (finance, notes, vie scolaire, documents, archive). */
export const ONGLETS_FICHE_SUPPLEMENTAIRES: Array<{ valeur: string; libelle: string; composant: ComponentType<{ eleve: Eleve }> }> = [
  { valeur: 'finance', libelle: 'Finance', composant: EcheancierEleve },
  { valeur: 'notes', libelle: 'Notes', composant: NotesEleve },
  { valeur: 'bulletins', libelle: 'Bulletins', composant: BulletinsEleve },
  { valeur: 'absences', libelle: 'Absences et discipline', composant: AbsencesEleve },
  { valeur: 'archive', libelle: 'Archive', composant: ArchiveEleve },
];
