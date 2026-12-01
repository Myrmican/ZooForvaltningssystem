# ZooForvaltningssystem

Dette er et lille program, hvor man kan holde styr på dyr i en Zoo.
Man kan oprette dyr, se en oversigt over dyr og slette dyr.

Hvert dyr har 5 værdier - inklusiv deres ID i databasen.
Ekslusiv ID'et, bliver disse værdier vist i programmet som, når man vælger et dyr.

Et dyr er opstillet som følgende i databasen:
id: INT med en længde på 11, med AUTO_INCREMENT på.
type: En string, der bliver vist som en readonly TextBox - dette er dyrets art.
name: En string, der bliver vist i listen, hvor du ser og vælger dyr.
isMale: En boolean, der bestemmer, om dyret er en hun eller han.
sound: En string, der bliver vist i en readonly TextBox.
