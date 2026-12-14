# Projet Santé

## Lancer le projet

La scène Unity de l'experimentation est `Scenario_Experimentation.unity`.
Une fois la scène lancée, deux fichiers csv sont créés dans le dossier `Resources/` : 
- `[time]-hit-log.csv` : les points de collisions entre les objets ;
- `[time]-log.csv` :  la trajectoire du personnage (position toute les secondes).

Le `GameObject` `CSVPositionViewer.cs` permet de prendre un fichier CSV en paramètre et créer des sphères dans la scène aux positions enregistrées dans le CSV. 

## Utilisation de l'IA

**Modèle Utilisé** : Ragarenn : Gemma4-31b (serveur ilaas).  
Le fichier `CSVPositionViewer.cs` a été généré par IA. Nous avons trouvé ca acceptable car cela ne faisait pas partie de la simulation, mais nous permettait d'analyser les résultats (fichiers csv) plus facilement.
Une partie du fichier `Script/raycasting.cs` a été généré/corrigé (la version initiale ne marchait pas : l'alternance ne se faisait pas) : 
```cs
// Only restart if an obstacle is still detected.
bool obstacleDetected = false;

foreach (int intensity in currentIntensities)
{
    if (intensity > seuil_min)
    {
        obstacleDetected = true;
        break;
    }
}

if (obstacleDetected)
    PlayNextVibration();
else
    last_direction = null;
```
