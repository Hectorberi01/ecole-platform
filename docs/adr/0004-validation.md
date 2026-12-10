# 0004 — Validation des entrées : le domaine d'abord

Statut : accepté (décembre 2026)

## Contexte

L'audit de décembre 2026 a relevé des pratiques différentes d'un service à l'autre : de 0 à 10 validateurs FluentValidation,
les autres services s'appuyant sur les objets valeur du domaine.

## Décision

- Le domaine porte TOUTES les règles métier : objets valeur (`Telephone`, `NomEcole`, `Montant`...) et méthodes d'agrégat qui renvoient un `Result`. Une règle n'est jamais écrite deux fois.
- FluentValidation ne vérifie que la forme de ce que le domaine ne voit pas :
  - listes saisies : non vides, bornées, sans doublon (`ReglesDeForme.ListeSaisie`, `SansDoublon`) ;
  - pièces jointes : PDF, JPG ou PNG de 5 Mo au plus (`ReglesDeForme.PieceAcceptable`) ;
  - pagination et filtres de lecture (`PaginationValidator`).
- Le validateur s'appelle `{Cas}Validator`, à côté de la commande ou de la requête. `ValidationBehavior` renvoie une 400 avec les erreurs par champ.
- Les validateurs existants qui doublent un objet valeur sont tolérés (ils donnent une erreur par champ aux formulaires) ; on n'en ajoute plus de ce type.

## Conséquences

- Une commande sans liste ni fichier n'a pas de validateur : c'est normal.
- Les tests de forme vont dans les tests de briques (`ReglesDeFormeTests`), les règles métier dans les tests de domaine.
- Vérifié dans chaque service par `LayerTests.Les_listes_fichiers_et_paginations_recus_ont_un_validateur` : toute commande ou requête qui reçoit une liste, un fichier (`Stream`) ou une `Pagination` a son validateur. Le nombre de validateurs par service n'est donc pas un indicateur : seules ces entrées en exigent un.
