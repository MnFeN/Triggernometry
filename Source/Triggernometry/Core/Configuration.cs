using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Serialization;
using Triggernometry.Core.Actions;
using Triggernometry.Core.Conditions;
using Triggernometry.Core.Serialization;
using Triggernometry.Core.Variables;
using Triggernometry.Localization;

namespace Triggernometry.Core
{

    public partial class Configuration
    {
        // Configuration Form

        #region General

        // Logging

        [XmlAttribute]
        public RealPlugin.DebugLevelEnum DebugLevel { get; set; } = RealPlugin.DebugLevelEnum.Info;

        [XmlAttribute]
        public string VerboseDebug // Old version
        {
            get
            {
                return null;
            }
            set
            {
                if (value == "true")
                {
                    DebugLevel = RealPlugin.DebugLevelEnum.Verbose;
                }
                else
                {
                    DebugLevel = RealPlugin.DebugLevelEnum.Info;
                }
            }
        }

        [XmlAttribute]
        public bool LogNormalEvents { get; set; } = true;

        [XmlAttribute]
        public bool LogVariableExpansions { get; set; } = false;

        [XmlAttribute]
        public int LogLimitError { get; set; } = 30000;

        [XmlAttribute]
        public int LogLimitWarning { get; set; } = 30000;

        [XmlAttribute]
        public int LogLimitCustom { get; set; } = 30000;

        [XmlAttribute]
        public int LogLimitCustom2 { get; set; } = 30000;

        [XmlAttribute]
        public int LogLimitInfo { get; set; } = 30000;

        [XmlAttribute]
        public int LogLimitVerbose { get; set; } = 30000;

        /// <summary>取得指定级别的日志保留数量；无配置项的内部级别沿用原上限。</summary>
        internal int GetLogLimit(RealPlugin.DebugLevelEnum level)
        {
            switch (level)
            {
                case RealPlugin.DebugLevelEnum.Error:
                    return LogLimitError;
                case RealPlugin.DebugLevelEnum.Warning:
                    return LogLimitWarning;
                case RealPlugin.DebugLevelEnum.Custom:
                    return LogLimitCustom;
                case RealPlugin.DebugLevelEnum.Custom2:
                    return LogLimitCustom2;
                case RealPlugin.DebugLevelEnum.Info:
                    return LogLimitInfo;
                case RealPlugin.DebugLevelEnum.Verbose:
                    return LogLimitVerbose;
                default:
                    return 30000;
            }
        }

        // Startup

        internal bool _ShowWelcomeHasBeenSet = false;
        private bool _ShowWelcome { get; set; } = true;

        [XmlAttribute]
        public bool ShowWelcome
        {
            get => _ShowWelcome;
            set
            {
                _ShowWelcome = value;
                _ShowWelcomeHasBeenSet = true;
            }
        }

        [XmlAttribute]
        public bool WarnAdmin { get; set; } = true;

        public enum UpdateCheckMethodEnum
        {
            Builtin,
            ACT,
            External
        }

        /// <summary> Whether to check for updates and show update notifications. </summary>
        [XmlAttribute]
        public UpdateNotificationsEnum UpdateNotifications { get; set; } = UpdateNotificationsEnum.Yes;

        private int _UpdateInterval = 60;
        [XmlAttribute]
        public int UpdateInterval
        {
            get => _UpdateInterval;
            set => _UpdateInterval = value < 5 ? 5 : value;
        }

        [XmlAttribute]
        public UpdateCheckMethodEnum UpdateCheckMethod { get; set; } = UpdateCheckMethodEnum.ACT;

        [XmlAttribute]
        public string UpdateExternalChannelUrl { get; set; } = "";

        // Startup Trigger/Folder

        public enum StartupTriggerTypeEnum
        {
            Trigger,
            Folder
        }

        [XmlAttribute]
        public StartupTriggerTypeEnum StartupTriggerType { get; set; } = StartupTriggerTypeEnum.Trigger;

        [XmlAttribute]
        public Guid StartupTriggerId { get; set; } = Guid.Empty;

        #endregion

        #region Audio

        /// <summary>
        /// Use simulated wave generator instead of Console.Beep() for ActionBeep. <br/>
        /// Console.Beep() might cause lagging on some PC. <br/>
        /// The simulated method also supports volume adjustment.
        /// </summary>
        [XmlIgnore]
        public bool UseSimulatedBeep { get; set; } = true;

        [XmlAttribute("UseSimulatedBeep")]
        public string Xml_UseSimulatedBeep
        {
            get => XmlAttr.Bool(UseSimulatedBeep, true);
            set => UseSimulatedBeep = XmlAttr.Bool(value);
        }

        /// <summary>
        /// Volume of the simulated beep (1-100). Only effective when using simulated beep instead of Console.Beep(). <br/>
        /// </summary>
        [XmlIgnore]
        public int SimulatedBeepVolume { get; set; } = 100;

        [XmlAttribute("SimulatedBeepVolume")]
        public string Xml_SimulatedBeepVolume
        {
            get => XmlAttr.Int(SimulatedBeepVolume, 100);
            set => SimulatedBeepVolume = XmlAttr.Int(value);
        }

        public enum AudioRoutingMethodEnum
        {
            None,
            Triggernometry,
            ACT,
            ExternalApplication
        }

        // Global volume adjustment

        [XmlAttribute]
        public int SfxVolumeAdjustment { get; set; } = 100;

        [XmlAttribute]
        public int TtsVolumeAdjustment { get; set; } = 100;

        // ACT hooks

        [XmlAttribute]
        public string UseACTForSound
        {
            get
            {
                return null;
            }
            set
            {
                bool temp = bool.Parse(value);
                if (temp == true)
                {
                    SoundMethod = AudioRoutingMethodEnum.ACT;
                }
                else
                {
                    SoundMethod = AudioRoutingMethodEnum.Triggernometry;
                }
            }
        }

        [XmlAttribute]
        public string UseACTForTTS
        {
            get
            {
                return null;
            }
            set
            {
                bool temp = bool.Parse(value);
                if (temp == true)
                {
                    TtsMethod = AudioRoutingMethodEnum.ACT;
                }
                else
                {
                    TtsMethod = AudioRoutingMethodEnum.Triggernometry;
                }
            }
        }

        [XmlAttribute]
        public int SoundRepCooldown { get; set; } = 500;

        [XmlAttribute]
        public int TtsRepCooldown { get; set; } = 500;

        [XmlAttribute]
        public AudioRoutingMethodEnum SoundMethod { get; set; } = AudioRoutingMethodEnum.Triggernometry;

        [XmlAttribute]
        public string SoundExternalApp { get; set; } = "";

        [XmlAttribute]
        public string SoundExternalAppArgs { get; set; } = "";

        [XmlAttribute]
        public AudioRoutingMethodEnum TtsMethod { get; set; } = AudioRoutingMethodEnum.Triggernometry;

        [XmlAttribute]
        public string TtsExternalApp { get; set; } = "";

        [XmlAttribute]
        public string TtsExternalAppArgs { get; set; } = "";

        #endregion

        #region Shortcuts

        [XmlAttribute]

        public bool EnableShortcutTemplates { get; set; } = true;
        public bool UseAbbrevInTemplates { get; set; } = true;
        public bool WrapTextWhenSelected { get; set; } = true;

        #endregion

        #region Caching

        [XmlAttribute]
        public int CacheImageExpiry { get; set; } = 518400;

        [XmlAttribute]
        public int CacheSoundExpiry { get; set; } = 518400;

        [XmlAttribute]
        public int CacheJsonExpiry { get; set; } = 10080;

        [XmlAttribute]
        public int CacheRepoExpiry { get; set; } = 518400;

        [XmlAttribute]
        public int CacheFileExpiry { get; set; } = 518400;

        #endregion

        #region Endpoint

        [XmlAttribute]
        public string HttpEndpoint { get; set; } = "http://localhost:51423/";

        [XmlAttribute]
        public bool StartEndpointOnLaunch { get; set; } = true;

        [XmlAttribute]
        public bool LogEndpoint { get; set; } = true;

        #endregion

        #region FFXIV

        [XmlAttribute]
        public bool FfxivLogNetwork { get; set; } = false;


        #endregion

        #region Substitutions

        public List<Substitution> Substitutions { get; set; } = new List<Substitution>();

        public class Substitution : IComparable
        {

            [Flags]
            public enum SubstitutionScopeEnum
            {
                CaptureGroup = 1,
                NumericExpression = 2,
                StringExpression = 4,
                TextToSpeech = 8
            }

            [XmlAttribute]
            public string SearchFor { get; set; }

            [XmlAttribute]
            public string ReplaceWith { get; set; }

            [XmlAttribute]
            public SubstitutionScopeEnum Scope { get; set; }

            /// <summary> Disabled substitutions stay in the list but are skipped. Only written to the config when false. </summary>
            [XmlAttribute]
            [DefaultValue(true)]
            public bool Enabled { get; set; } = true;

            /// <summary> Treat SearchFor as a regular expression. Only written to the config when true. </summary>
            [XmlAttribute]
            [DefaultValue(false)]
            public bool IsRegex { get; set; }

            private static readonly ConcurrentDictionary<string, Regex> _regexCache = new ConcurrentDictionary<string, Regex>();

            public string Replace(string input)
            {
                if (!IsRegex)
                {
                    return input.Replace(SearchFor, ReplaceWith);
                }
                try
                {
                    Regex rx = _regexCache.GetOrAdd(SearchFor,
                        pattern => new Regex(pattern, RegexOptions.Compiled, TimeSpan.FromMilliseconds(200)));
                    return rx.Replace(input, ReplaceWith ?? "");
                }
                catch (Exception ex) when (ex is ArgumentException || ex is RegexMatchTimeoutException)
                {
                    // Invalid or runaway pattern: keep the original text.
                    return input;
                }
            }

            public int CompareTo(object obj)
            {
                Substitution b = (Substitution)obj;
                int x = SearchFor.CompareTo(b.SearchFor);
                if (x != 0)
                {
                    return x;
                }
                x = ReplaceWith.CompareTo(b.ReplaceWith);
                if (x != 0)
                {
                    return x;
                }
                return Scope.CompareTo(b.Scope);
            }
        }

        public string PerformSubstitution(string input, Substitution.SubstitutionScopeEnum scope)
        {
            foreach (Substitution rep in Substitutions)
            {
                if (rep.Enabled && (rep.Scope & scope) == scope)
                {
                    input = rep.Replace(input);
                }
            }
            return input;
        }

        #endregion

        #region Constants

        public SerializableDictionary<string, VariableScalar> Constants { get; set; } = new SerializableDictionary<string, VariableScalar>();

        #endregion

        #region Security

        public class APIUsage
        {

            [XmlAttribute]
            public string Name { get; set; }

            [XmlAttribute]
            public bool AllowLocal { get; set; }

            [XmlAttribute]
            public bool AllowRemote { get; set; }

            [XmlAttribute]
            public bool AllowAdmin { get; set; }

        }

        [Flags]
        public enum ScriptUsageEnum
        {
            None = 0,
            AllowLocal = 1,
            AllowRemote = 2,
            AllowAdmin = 4
        }

        private bool SecuritySettingsLocked { get; set; } = false;

        private List<APIUsage> _APIUsages { get; set; } = new List<APIUsage>();
        public List<APIUsage> APIUsages
        {
            get => SecuritySettingsLocked == false ? _APIUsages : null;
            set
            {
                if (SecuritySettingsLocked == false) _APIUsages = value;
            }
        }

        
        private ScriptUsageEnum _UnsafeUsage = ScriptUsageEnum.None;
        public ScriptUsageEnum UnsafeUsage
        {
            get => _UnsafeUsage;
            set
            {
                if (SecuritySettingsLocked == false) _UnsafeUsage = value;
            }
        }

        private ScriptUsageEnum _DynamicUsage = ScriptUsageEnum.None;
        public ScriptUsageEnum DynamicUsage
        {
            get => _DynamicUsage;
            set
            {
                if (SecuritySettingsLocked == false) _DynamicUsage = value;
            }
        }

        internal List<APIUsage> GetAPIUsages()
        {
            List<APIUsage> l = new List<APIUsage>();
            foreach (APIUsage a in _APIUsages)
            {
                l.Add(new APIUsage() { Name = a.Name, AllowLocal = a.AllowLocal, AllowRemote = a.AllowRemote, AllowAdmin = a.AllowAdmin });
            }
            return l;
        }

        private void AddAPIUsage(APIUsage au, bool overwrite)
        {
            var ax = (from aus in _APIUsages where aus.Name.CompareTo(au.Name) == 0 select aus).FirstOrDefault();
            if (ax == null)
            {
                _APIUsages.Add(au);
            }
            else if (overwrite == true)
            {
                ax.AllowLocal = au.AllowLocal;
                ax.AllowRemote = au.AllowRemote;
                ax.AllowAdmin = au.AllowAdmin;
            }
        }

        private void SetUnsafeUsage(ScriptUsageEnum us)
        {
            _UnsafeUsage = us;
        }

        private void SetDynamicUsage(ScriptUsageEnum us)
        {
            _DynamicUsage = us;
        }

        #endregion

        #region Miscellaneous

        // Default Settings

        public Trigger TemplateTrigger = new Trigger() { Enabled = true, Condition = new ConditionGroup() { Grouping = ConditionGroup.CndGroupingEnum.Or, Enabled = false } };

        [XmlAttribute]
        public bool UseTemplateTrigger { get; set; } = false;

        // User Interface

        [XmlAttribute]
        public bool UiFontDefault { get; set; } = true;

        [XmlAttribute]
        public string UiFontName { get; set; } = null;

        [XmlAttribute]
        public float UiFontSize { get; set; } = 10.0f;

        [XmlAttribute]
        public ActionOverlayText.EffectEnum UiFontEffect { get; set; } = ActionOverlayText.EffectEnum.None;

        [XmlAttribute]
        public bool TestIgnoreConditionsByDefault { get; set; } = true;

        [XmlAttribute]
        public bool ActionAsyncByDefault { get; set; } = true;

        [XmlAttribute]
        public bool DeveloperMode { get; set; } = false;

        [XmlAttribute]
        public bool AutoComplete { get; set; } = true;

        [XmlAttribute]
        public bool AutosaveEnabled { get; set; } = false;

        [XmlAttribute]
        public int AutosaveInterval { get; set; } = 5;

        // Aura control

        [XmlAttribute]
        public string WindowToMonitor { get; set; } = "FINAL FANTASY XIV";

        [XmlAttribute]
        public bool UseScarborough { get; set; } = true;

        #endregion

        // Others

        #region Test Input

        [XmlAttribute]
        public int TestInputDestination { get; set; } = -1;

        [XmlAttribute]
        public int TestInputZoneType { get; set; } = -1;

        #endregion

        #region Main UI / Others

        public Folder Root = new Folder { 
            Name = I18n.Translate("internal/Configuration/local", "Local triggers") 
        };

        public RepositoryFolder RepositoryRoot = new RepositoryFolder { 
            Name = I18n.Translate("internal/Configuration/remote", "Remote triggers") 
        };

        public VariableStore PersistentVariables { get; set; } = new VariableStore();

        public enum UpdateNotificationsEnum
        {
            Undefined,
            Yes,
            No
        }

        [XmlAttribute]
        public UpdateNotificationsEnum DefaultRepository { get; set; } = UpdateNotificationsEnum.Undefined;

        [XmlAttribute]
        public string Language { get; set; }

        #endregion

        /// <summary>
        /// Last plugin version for which the changelog prompt has already been shown. <br />
        /// Used to avoid showing the same changelog prompt again after an auto-update or restart.
        /// </summary>
        [XmlAttribute]
        public string PreviousNotifiedPluginVersion { get; set; } = "1";

        [XmlAttribute]
        public string PluginVersion { get; set; } = Assembly.GetExecutingAssembly().GetName().Version.ToString();

        internal bool isNew = true;
        internal DateTime lastWrite = DateTime.Now;
        internal string corruptRecoveryError = "";

        /// <summary>
        /// Unique identifier for the current user, used in custom configurations.
        /// </summary>
        [XmlIgnore]
        public Guid Id => _id.Value;
        private static readonly Lazy<Guid> _id = new Lazy<Guid>(() => LoadOrCreateUserId());

        public Configuration()
        {
            Constants["TelestoEndpoint"] = new VariableScalar("localhost");
            Constants["TelestoPort"] = new VariableScalar("45678");
            Constants["OBSWebsocketEndpoint"] = new VariableScalar("localhost");
            Constants["OBSWebsocketPort"] = new VariableScalar("4455");
            Constants["OBSWebsocketPassword"] = new VariableScalar("");
            Constants["TriggernometryEndpoint"] = new VariableScalar("http://localhost:51423/");
            Constants["XivExtractedCsvPath"] = new VariableScalar("");
        }

        /*
        Paladin		19
        Gladiator	1
        Warrior		21
        Marauder	3
        Dark Knight	32
        Gunbreaker  37
        White Mage	24
        Conjurer	6
        Scholar		28
        Astrologian	33
        Sage        40
        Monk		20
        Pugilist	2
        Dragoon		22
        Lancer		4
        Ninja		30
        Rogue		29
        Samurai		34
        Reaper      39
        Viper       41
        Bard		23
        Archer		5
        Machinist	31
        Dancer      38
        Black Mage	25
        Pictomancer 42
        Thaumaturge	7
        Summoner	27
        Arcanist	26
        Red Mage	35
        Blue Mage	36
         */

        // in case the ACT folder is given by another user
        private static Guid LoadOrCreateUserId()
        {
            // location: LocalAppData\Triggernometry\user_guid.txt

            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Triggernometry"
            );

            string file = Path.Combine(dir, "user_guid.txt");

            try
            {
                Directory.CreateDirectory(dir);

                if (File.Exists(file))
                {
                    string text = File.ReadAllText(file).Trim();

                    if (Guid.TryParse(text, out Guid g))
                    {
                        return g;
                    }
                }

                Guid newId = Guid.NewGuid();
                File.WriteAllText(file, newId.ToString());
                return newId;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), I18n.Translate("internal/Configuration/configtitle", "Triggernometry configuration"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Guid.Empty;
            }
        }

    }

}
