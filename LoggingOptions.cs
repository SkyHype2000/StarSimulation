using System;
using System.Collections.Generic;
using System.Text;

namespace Star_Simulation
{
    internal class LoggingOptions
    {
        public static string Logging_FolderName = $"log/";
        public static string Logging_FileDate = DateTime.Now.ToString("ddMMyyyyHHmmss");

        public static string Logging_FileName = Logging_FileDate + ".log";

        public static bool MasterLogSwitch = true;

        public static class Logging_ObjectGeneration
        {
            public static bool Logging = (true) && MasterLogSwitch;
            public static bool Force = (false) && MasterLogSwitch;

            public static bool Star = ((true && Logging) || Force) && MasterLogSwitch;
            public static bool Planet = (true && Logging) || Force;
            public static bool ProtoPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool DwarfPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool Asteroid = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool AsteroidBelt = ((true && Logging) || Force) && MasterLogSwitch;
            public static bool PlacingTrys = ((false && Logging) || Force) && MasterLogSwitch;

            /// <summary>
            /// If the Object Generation Should be Logged into a File
            /// </summary>
            public static bool File = true;
            /// <summary>
            /// Force the File Logging of the Object Generation
            /// </summary>
            public static bool ForceFile = (false) && MasterLogSwitch;
            public static bool StarFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool ProtoPlanetFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool DwarfPlanetFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool PlanetFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool AsteroidBeltFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool AsteroidFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool PlacingTrysFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool FinalFile = ((false && File) || ForceFile) && MasterLogSwitch;
        }

        public static class Logging_Name
        {
            public static bool Logging = (false) && MasterLogSwitch;
            /// <summary>If the Name Generation Logging File Should contain the Names of Asteroids.</summary>
            public static bool Asteroids = (false) && MasterLogSwitch;

            /// <summary>Logging File of the Name Generation</summary>
            public static string FileName = $"{Logging_FileDate}_namegeneration.log";
            public static string FolderName = $"{Logging_FolderName}/namegeneration";
        }

        public static class Logging_JSON
        {
            public static bool Logging = (true) && MasterLogSwitch;
            public static bool Force = (true) && MasterLogSwitch;
            public static string FolderName = $"{Logging_FolderName}/objectGeneration/stellarSystem";
            public static bool ClearJSONFolderAtStartup = (true) && MasterLogSwitch;

            public static bool Star = ((true && Logging) || Force) && MasterLogSwitch;
            public static string Star_FolderName = $"{FolderName}/star";
            public static bool Planet = ((false && Logging) || Force) && MasterLogSwitch;
            public static string Planet_FolderName = $"{FolderName}/planet";
            public static bool ProtoPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static string ProtoPlanet_FolderName = $"{FolderName}/protoPlanet";
            public static bool DwarfPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static string DwarfPlanet_FolderName = $"{FolderName}/dwarfPlanet";
            public static bool Asteroid = ((false && Logging) || Force) && MasterLogSwitch;
            public static string Asteroid_FolderName = $"{FolderName}/asteroid";
            public static bool AsteroidBelt = ((false && Logging) || Force) && MasterLogSwitch;
            public static string AsteroidBelt_FolderName = $"{FolderName}/asteroidBelt";
        }

        public static class Logging_ResourceGeneration
        {
            /// <summary>
            /// Loggs The Generation of RawResources.
            /// </summary>
            public static bool Logging = (false) && MasterLogSwitch;
            /// <summary>
            /// Force the Logging of The Generation of RawResources.
            /// </summary>
            public static bool Force = (false) && MasterLogSwitch;
            public static bool Star = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool ProtoPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool DwarfPlanet = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool Planet = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool AsteroidBelt = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool Asteroid = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool BuildResource = ((false && Logging) || Force) && MasterLogSwitch;
            public static bool ResourceList = ((false && Logging) || Force) && MasterLogSwitch;

            /// <summary>
            /// If the Resource Generation Should be Logged into a File
            /// </summary>
            public static bool File = (true) && MasterLogSwitch;
            /// <summary>
            /// Force the File Logging of the Resource Generation
            /// </summary>
            public static bool ForceFile = (false) && MasterLogSwitch;

            public static bool StarFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool ProtoPlanetFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool DwarfPlanetFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool PlanetFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool AsteroidBeltFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool AsteroidFile = ((false && File) || ForceFile) && MasterLogSwitch;
            public static bool BuildResourceFile = ((true && File) || ForceFile) && MasterLogSwitch;
            public static bool ResourceListFile = ((true && File) || ForceFile) && MasterLogSwitch;
        }
    }
}
