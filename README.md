# Exploration en Réalité Augmentée du Cœur Humain
## Objectif pédagogique
Permettre aux apprenants de visualiser un cœur humain en 3D grâce à la réalité augmentée, d’observer sa structure anatomique et d’écouter une courte description audio expliquant son fonctionnement.
## Fonctionnalités du projet
### 1- Détection d’image cible
•	L’application utilise Vuforia pour détecter une image anatomique du cœur.
•	Lorsque l’image est reconnue, le contenu RA apparaît automatiquement.
### 2- Affichage du modèle 3D
•	Un modèle 3D réaliste du cœur humain est affiché au-dessus de la cible.
### 3- Animation automatique
•	Le cœur effectue une rotation complète lorsqu’il est détecté.
•	Après la rotation, l’utilisateur peut librement zoomer et manipuler le modèle.
### 4- Lecture audio (voix off)
•	Une courte narration est jouée, lors de la première détection.
## Technologies utilisées
•	Unity 2022

•	Vuforia Engine

•	C# (scripts Unity)

•	Modèle 3D du cœur

•	Audio narration .mp3

## Structure du projet

<img width="146" height="241" alt="explorer" src="https://github.com/user-attachments/assets/a156d973-2b81-4212-acad-3053506d0ead" />

## Fonctionnement du script principal
•	Détecte l’image via Vuforia
•	Lance une rotation + audio (une seule fois)
•	Permet la manipulation libre après rotation
•	Masque le modèle et coupe l’audio si la cible est perdue
## Hiérarchie

<img width="140" height="74" alt="hierarchie1" src="https://github.com/user-attachments/assets/1128510b-fcae-4970-a734-c364ca0fa1ea" />

## Scène

<img width="355" height="332" alt="scene" src="https://github.com/user-attachments/assets/a8c9287e-f1f2-44ee-83f5-3215f9ce1609" />

## Fichier apk

https://drive.google.com/file/d/1e_FmFQjWc14TfXNFyBMHa-9OUmgXkcTb/view?usp=sharing

## Vidéo démonstrative

https://github.com/user-attachments/assets/376a8892-f542-4575-b4b4-d6b98b2577c9



