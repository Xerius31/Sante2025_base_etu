# Projet Santé

## Lancer le projet

La scène Unity de l'experimentation est `Scenario_Experimentation.unity`.
Une fois la scène lancée, deux fichiers csv sont créés dans le dossier `Resources/` : 
- `[time]-hit-log.csv` : les points de collisions entre les objets ;
- `[time]-log.csv` :  la trajectoire du personnage (position toute les secondes).

Le `GameObject` `CSVPositionViewer.cs` permet de prendre un fichier CSV en paramètre et créer des sphères dans la scène aux positions enregistrées dans le CSV. 


## Utilisation de l'IA

Seul le fichier `CSVPositionViewer.cs` a été généré par IA. La partie générée est celle permettant de créer les sphère dans la scène unity.

