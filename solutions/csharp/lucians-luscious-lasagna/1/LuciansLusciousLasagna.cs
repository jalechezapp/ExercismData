class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven(){
        return 40;
    }

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int minutesUsed)
    {
        return (this.ExpectedMinutesInOven() - minutesUsed) ;
    }

    
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int nbCouches){
        // Une couche = 2 mins
        return nbCouches * 2;
    }

    
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int nbCouches, int minPasse){
        return (nbCouches * 2) + minPasse;
    }
}
