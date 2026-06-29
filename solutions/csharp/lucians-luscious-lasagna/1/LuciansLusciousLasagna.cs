using System;

public class Lasagna
{
    // Temps de cuisson attendu
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    // Temps restant dans le four
    public int RemainingMinutesInOven(int minutesInOven)
    {
        return ExpectedMinutesInOven() - minutesInOven;
    }

    // Temps de préparation
    public int PreparationTimeInMinutes(int numberOfLayers)
    {
        return numberOfLayers * 2;
    }

    // Temps total écoulé
    public int ElapsedTimeInMinutes(int numberOfLayers, int minutesInOven)
    {
        return PreparationTimeInMinutes(numberOfLayers) + minutesInOven;
    }
}