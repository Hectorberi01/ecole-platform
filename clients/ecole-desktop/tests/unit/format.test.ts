import { describe, expect, it } from 'vitest';
import { enLettres, fcfa, pourcent } from '../../src/domain/format';

describe('montants en lettres (reçus, bulletins de paie)', () => {
  it.each([
    [1, 'un'],
    [17, 'dix-sept'],
    [21, 'vingt et un'],
    [71, 'soixante et onze'],
    [80, 'quatre-vingts'],
    [91, 'quatre-vingt-onze'],
    [200, 'deux cents'],
    [201, 'deux cent un'],
    [1_000, 'mille'],
    [80_000, 'quatre-vingt mille'],
    [125_000, 'cent vingt-cinq mille'],
    [200_000, 'deux cent mille'],
    [1_000_000, 'un million'],
    [2_450_500, 'deux millions quatre cent cinquante mille cinq cents'],
  ])('%i -> %s', (n, attendu) => {
    expect(enLettres(n)).toBe(attendu);
  });
});

describe('formats', () => {
  it('FCFA avec séparateur de milliers', () => {
    expect(fcfa(125000).replace(/\s/g, ' ')).toBe('125 000 FCFA');
  });
  it('pourcentage à une décimale', () => {
    expect(pourcent(81.45).replace(/\s/g, ' ')).toBe('81,5 %');
  });
});
