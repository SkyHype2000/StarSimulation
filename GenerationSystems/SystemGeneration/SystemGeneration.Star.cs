using static Star_Simulation.Program;
using static Star_Simulation.Calculation;
using static Star_Simulation.Random;
using static Star_Simulation.Systems;
using static Star_Simulation.Spectral;
using static Star_Simulation.Luminosity;
using static Star_Simulation.CExceptions;
using static Star_Simulation.Libary;
using static Star_Simulation.Export;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Text.Json.Serialization;
using static Star_Simulation.LoggingOptions;
using System.Reflection.Metadata.Ecma335;

namespace Star_Simulation
{
    internal partial class SystemGeneration
    {
        public static ulong StarNum = 0;
        public static ulong AllObjectNum = 0;

        /// <summary>Generiert ein Stern</summary>
        public static MyStar GenerateStar(SeedRandom startseed)
        {
            MyStarGeneration starGeneration = new MyStarGeneration();

            string id = $"{(StarNum):X16}-{startseed.NextID(4, 8)}";
            starGeneration.ID = id;

            SeedRandom seed = new SeedRandom($"{StarNum:X16}-{startseed.pos}");

            string name = GenerateNameMarkov(seed, StarNames, GenerateName2_MinMaxStarDefault);
            starGeneration.Name = name;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"Generating the Star {id} \"{name}\" with the seed {seed.seed}.");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Generating the Star {id} \"{name}\" with the seed {seed.seed}.");

            double mass = GetStarMass(seed);
            starGeneration.Mass = mass;
            double radius = GetStarRadius(mass);
            starGeneration.Radius = radius;

            SubspectralClass subspectralClass = GetSubspectral(mass);
            starGeneration.SubSpectralClass = subspectralClass;

            float norm = CalculateNorm(mass, subspectralClass);
            starGeneration.Norm = norm;

            float temperature = CalculateStarSurfaceTemperatureNorm(norm, subspectralClass);
            starGeneration.Temperature = temperature;

            double watt = CalculateStarWatt(temperature, radius);
            starGeneration.Watt = watt;

            ILuminosityClass luminosityClass = GetLuminosityClassByRadius(radius);
            starGeneration.LuminosityClass = luminosityClass;

            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force)
            {
                ConsoleLog([
                    $"Mass:           {mass} kg",
                    $"Radius:         {radius} m",
                    $"Norm:           {norm}",
                    $"Temperature:    {temperature} °K",
                    $"Watt:           {watt} W",
                    $"Spectral-Class: {subspectralClass.ParentSpectralClass.Class}{subspectralClass.SubClass}",
                    $"Lum-Class:      {luminosityClass.Class}"
                    ]);
            }
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile)
            {
                LogWrite([
                    $"Mass:           {mass} kg",
                    $"Radius:         {radius} m",
                    $"Norm:           {norm}",
                    $"Temperature:    {temperature} °K",
                    $"Watt:           {watt} W",
                    $"Spectral-Class: {subspectralClass.ParentSpectralClass.Class}{subspectralClass.SubClass}",
                    $"Lum-Class:      {luminosityClass.Class}"
                    ]);
            }

            MyStellarSystem stellarSystem = GenerateStellarSystem(seed, starGeneration);
            starGeneration.StellarSystem = stellarSystem;

            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force)
                ConsoleLog($"Generated the {subspectralClass.ParentSpectralClass.Class}{subspectralClass.SubClass} {subspectralClass.ParentSpectralClass.StarColorName} Star \"{name}\" with: {stellarSystem.StellarObjects.Count} Stellar Objects and {stellarSystem.StellarEvents.Count} Stellar Events;");
            if ((Logging_ObjectGeneration.Star && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile)
                LogWrite($"Generated the {subspectralClass.ParentSpectralClass.Class}{subspectralClass.SubClass} {subspectralClass.ParentSpectralClass.StarColorName} Star \"{name}\" with: {stellarSystem.StellarObjects.Count} Stellar Objects and {stellarSystem.StellarEvents.Count} Stellar Events;");

            if (Logging_Name.Logging) stellarSystem.StellarObjects.ForEach((e) =>
            {
                if (!Directory.Exists(Logging_Name.FolderName)) Directory.CreateDirectory(Logging_Name.FolderName);
                else
                {
                    Directory.Delete(Logging_Name.FolderName, true);
                    Directory.CreateDirectory(Logging_Name.FolderName);
                }
            });
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.FinalFile) || Logging_ObjectGeneration.ForceFile) stellarSystem.StellarObjects.ForEach((e) =>
            {
                LogWrite($"[{e.Seed.PadRight(80)}] {e.Name} m={e.Mass}kg", Logging_FolderName);
            });

            StarNum++;
            AllObjectNum += (ulong)stellarSystem.StellarObjects.Count;

            return ReturnStarInformation(starGeneration);
        }

        /// <summary>Generates A Stellar System</summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static MyStellarSystem GenerateStellarSystem(SeedRandom seed, MyStarGeneration StarParent)
        {
            uint actualMax(uint v, uint c) { return ((int)c - (int)(v) <= 0) ? c : v; }

            if (StarParent.Radius == null) throw new MyObjectGenerationValueException("(MyStellarSystem).GenerateStellarSystem.StarParent.Radius");

            uint ObjectNum = 0;

            MyStellarSystem stellarSystem = new MyStellarSystem()
            {
                StellarObjects = new List<IMyStellarObject>(),
                StellarEvents = new List<IMyStellarEvent>()
            };

            uint credits = 0;

            uint totalObjectAmount = GC_Settings.ObjectsStellarSystem ? seed.Next(GC_Star.RangeObjectsStellarSystem.Max, GC_Star.RangeObjectsStellarSystem.Min) : 0;
            credits = totalObjectAmount;
            credits -= (GC_Settings.AsteroidsStellarSystem && GC_Star.RangeAsteroidsStellarSystem.Min > 0) ? GC_Star.RangeAsteroidsStellarSystem.Min : 0;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force)
                ConsoleLog([
                    $"totalObjectAmount:   {totalObjectAmount.ToString().PadLeft(4, '0')}",
                    $"Credits:             {credits.ToString().PadLeft(4, '0')}"]);
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile)
                LogWrite([
                    $"totalObjectAmount:   {totalObjectAmount.ToString().PadLeft(4, '0')}",
                    $"Credits:             {credits.ToString().PadLeft(4, '0')}"]);

            uint asteroidFieldAmount = GC_Settings.AsteroidFieldsStellarSystem ? seed.Next(actualMax(GC_Star.RangeAsteroidFieldsStellarSystem.Max, credits), GC_Star.RangeAsteroidFieldsStellarSystem.Min, true) : 0;
            credits -= asteroidFieldAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"asteroidFieldAmount: {asteroidFieldAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"asteroidFieldAmount: {asteroidFieldAmount.ToString().PadLeft(4, '0')}");

            uint planetAmount = GC_Settings.PlanetsStellarSystem ? seed.Next(actualMax(GC_Star.RangePlanetsStellarSystem.Max, credits), GC_Star.RangePlanetsStellarSystem.Min, true) : 0;
            credits -= planetAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"planetAmount:        {planetAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"planetAmount:        {planetAmount.ToString().PadLeft(4, '0')}");

            uint protoPlanetAmount = GC_Settings.ProtoPlanetsStellarSystem ? seed.Next(actualMax(GC_Star.RangeProtoplanetsStellarSystem.Max, credits), GC_Star.RangeProtoplanetsStellarSystem.Min, true) : 0;
            if (asteroidFieldAmount == 0) protoPlanetAmount = 0;
            credits -= protoPlanetAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"protoPlanetAmount:   {protoPlanetAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"protoPlanetAmount:   {protoPlanetAmount.ToString().PadLeft(4, '0')}");

            uint dwarfPlanetAmount = GC_Settings.DwarfPlanetsStellarSystem ? seed.Next(actualMax(GC_Star.RangeDwarfPlanetsStellarSystem.Max, credits), GC_Star.RangeDwarfPlanetsStellarSystem.Min, true) : 0;
            if (asteroidFieldAmount == 0) dwarfPlanetAmount = 0;
            credits -= dwarfPlanetAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"dwarfPlanetAmount:   {dwarfPlanetAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"dwarfPlanetAmount:   {dwarfPlanetAmount.ToString().PadLeft(4, '0')}");

            uint cometAmount = GC_Settings.CometsStellarSystem ? seed.Next(actualMax(GC_Star.RangeCometsStellarSystem.Max, credits), GC_Star.RangeCometsStellarSystem.Min, true) : 0;
            credits -= cometAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"cometAmount:         {cometAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"cometAmount:         {cometAmount.ToString().PadLeft(4, '0')}");

            // Astroids has to be enabled if you want to make sure, that the System is always using all Credits
            uint astroidAmount = GC_Settings.AsteroidsStellarSystem ? (credits + GC_Star.RangeAsteroidsStellarSystem.Min) : 0;
            credits -= astroidAmount;
            if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.Star) || Logging_ObjectGeneration.Force) ConsoleLog($"astroidAmount:       {astroidAmount.ToString().PadLeft(4, '0')}");
            if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.StarFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"astroidAmount:       {astroidAmount.ToString().PadLeft(4, '0')}");

            double lastOrbitalHeight = (double)StarParent.Radius;

            MinMax<double> OrbitalRange = GC_Planet.RangeDistanceBetweenPlanets.Clone();

            MinMax<double>[] AsteroidFieldRadiuseses = new MinMax<double>[asteroidFieldAmount];

            MinMax<double>[] PlanetSOIHeights = new MinMax<double>[planetAmount];

            double lastAsteroidOuterRadius = seed.Next(GC_SpaceRock.AsteroidBeltStartingDistance);

            /**
             * Planet Generation:
             * First: Asteroid Field + Proto Planets
             * Sec: Dwarf Planets
             * Third: Actual Planets
             */

            for (int i = 0; i < asteroidFieldAmount; i++)
            {
                MyAsteroidBelt astBelt = GenerateAsteroidBelt(StarParent, i, lastAsteroidOuterRadius, i == 0);
                if ((Logging_JSON.Logging && Logging_JSON.AsteroidBelt) || Logging_JSON.Force) LogWrite(JsonSerializer.Serialize(astBelt), $"{Logging_FolderName}/lastAsteroidBelt.json", true, true);
                stellarSystem.StellarObjects.Add(astBelt);
                AsteroidFieldRadiuseses[i] = new MinMax<double>(astBelt.InnerRadius, astBelt.OuterRadius);
                lastAsteroidOuterRadius = astBelt.OuterRadius;
                ObjectNum++;
            }

            for (int i = 0; i < protoPlanetAmount; i++)
            {
                MyProtoPlanet protoPlanet = GenerateProtoPlanet(StarParent, ObjectNum, AsteroidFieldRadiuseses);
                if ((Logging_JSON.Logging && Logging_JSON.ProtoPlanet) || Logging_JSON.Force) LogWrite(JsonSerializer.Serialize(protoPlanet), $"{Logging_FolderName}/lastProtoPlanet.json", true, true);
                stellarSystem.StellarObjects.Add(protoPlanet);
                if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.ProtoPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Generated the Proto Planet {protoPlanet.ID} \"{protoPlanet.Name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {protoPlanet.ID}.");
                if (Logging_ObjectGeneration.File && Logging_ObjectGeneration.ProtoPlanetFile || Logging_ObjectGeneration.ForceFile) LogWrite($"Generated the Proto Planet {protoPlanet.ID} \"{protoPlanet.Name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {protoPlanet.ID}.");
                ObjectNum++;
            }

            for (int i = 0; i < dwarfPlanetAmount; i++)
            {
                MyDwarfPlanet dwarfPlanet = GenerateDwarfPlanet(StarParent, ObjectNum, AsteroidFieldRadiuseses);
                if ((Logging_JSON.Logging && Logging_JSON.DwarfPlanet) || Logging_JSON.Force) LogWrite(JsonSerializer.Serialize(dwarfPlanet), $"{Logging_FolderName}/lastDwarfPlanet.json", true, true);
                stellarSystem.StellarObjects.Add(dwarfPlanet);
                ObjectNum++;
                if ((Logging_ObjectGeneration.Logging && Logging_ObjectGeneration.DwarfPlanet) || Logging_ObjectGeneration.Force) ConsoleLog($"Generated the Dwarf Planet {dwarfPlanet.ID} \"{dwarfPlanet.Name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {dwarfPlanet.ID}.");
                if ((Logging_ObjectGeneration.File && Logging_ObjectGeneration.DwarfPlanetFile) || Logging_ObjectGeneration.ForceFile) LogWrite($"Generated the Dwarf Planet {dwarfPlanet.ID} \"{dwarfPlanet.Name}\" of {StarParent.ID} \"{StarParent.Name}\" with the seed {dwarfPlanet.ID}.");
            }

            for (int i = 0; i < planetAmount; i++)
            {
                lastPlanet = GeneratePlanet(StarParent, ObjectNum, lastOrbitalHeight, AsteroidFieldRadiuseses);
                if ((Logging_JSON.Logging && Logging_JSON.Planet) || Logging_JSON.Force) LogWrite(JsonSerializer.Serialize(lastPlanet), $"{Logging_FolderName}/lastPlanet.json", true, true);
                stellarSystem.StellarObjects.Add(lastPlanet);
                lastOrbitalHeight = lastPlanet.Orbit.OrbitalRadiusApogee;

                if (lastPlanet.Orbit.OrbitalRadiusPerigee < OrbitalRange.Min || i == 0) OrbitalRange.Min = lastPlanet.Orbit.OrbitalRadiusPerigee - CalculateSOI(lastPlanet.Mass, (double)StarParent.Mass!, lastPlanet.Orbit.OrbitalRadiusPerigee);
                if (lastPlanet.Orbit.OrbitalRadiusApogee > OrbitalRange.Max) OrbitalRange.Max = lastPlanet.Orbit.OrbitalRadiusApogee + CalculateSOI(lastPlanet.Mass, (double)StarParent.Mass!, lastPlanet.Orbit.OrbitalRadiusApogee);

                MinMax<double> SOIHeight = new MinMax<double>(lastPlanet.Orbit.OrbitalRadiusPerigee - CalculateSOI(lastPlanet.Mass, (double)StarParent.Mass!, lastPlanet.Orbit.OrbitalRadiusPerigee),
                    lastPlanet.Orbit.OrbitalRadiusApogee + CalculateSOI(lastPlanet.Mass, (double)StarParent.Mass!, lastPlanet.Orbit.OrbitalRadiusApogee));
                PlanetSOIHeights[i] = SOIHeight;

                ObjectNum++;
            }
            lastPlanet = null;

            OrbitalRange *= 1.01;
            for (int i = 0; i < astroidAmount; i++)
            {
                stellarSystem.StellarObjects.Add(GenerateAsteroid(StarParent, i, OrbitalRange, PlanetSOIHeights));
                ObjectNum++;
            }

            // I'am Hungry, i will go eat something lol

            return stellarSystem;

            throw new NotImplementedException();
        }
    }
}
