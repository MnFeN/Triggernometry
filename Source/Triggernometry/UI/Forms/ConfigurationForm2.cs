using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Triggernometry.Core;
using Triggernometry.Core.Serialization;
using Triggernometry.Core.Variables;
using Triggernometry.Localization;
using Triggernometry.UI.CustomControls;
using Triggernometry.Core.Actions;
using static Triggernometry.UI.Forms.ActionForm;

namespace Triggernometry.UI.Forms
{

    public partial class ConfigurationForm2 : MemoryForm<ConfigurationForm2>
    {

        internal RealPlugin plug;
        private List<Configuration.Substitution> subs = new List<Configuration.Substitution>();
        // What the list shows: subs, filtered and sorted. The order in subs (= order of execution) is not affected.
        private List<Configuration.Substitution> subsView = new List<Configuration.Substitution>();
        private DataGridViewColumn subsSortColumn = null;
        private bool subsSortDescending = false;
        private bool? subsFilterEnabled = null;
        private bool? subsFilterRegex = null;
        private Configuration.Substitution.SubstitutionScopeEnum subsFilterScopes = 0;
        private bool subsFilterNoScope = false;
        private int subsHotClearColumn = -1;
        private readonly Image subsClearIcon;
        private const int SubsHeaderIconSize = 9;
        private const int SubsHeaderButtonSize = 16;
        // Button including the space around it.
        private const int SubsHeaderSideWidth = 20;
        private const int SubsHeaderTextMargin = 4;
        private static readonly TextFormatFlags SubsHeaderTextFlags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoClipping;
        private Trigger template = new Trigger();
        private Dictionary<string, VariableScalar> consts = new Dictionary<string, VariableScalar>();
        private List<Tuple<DateTime, string>> teleHistory = new List<Tuple<DateTime, string>>();

        public ConfigurationForm2()
        {
            InitializeComponent();
            // Same icons as in the main window.
            ComponentResourceManager mainResources = new ComponentResourceManager(typeof(UserInterface));
            btnSubSave.Image = (Image)mainResources.GetObject("btnSaveConfig.Image");
            subsClearIcon = (Image)mainResources.GetObject("btnRemoveTrigger.Image");
            foreach (Control c in pnlMenu.Controls)
            {
                if (c is MenuButton)
                {
                    MenuButton mb = (MenuButton)c;
                    mb.CheckedChanged += Mb_CheckedChanged;
                }
            }
            lblHeader.Tag = I18n.DoNotTranslate;
            if (DesignMode == false)
            {
                tbcMain.ItemSize = new Size(0, 1);
                tbcMain.SizeMode = TabSizeMode.Fixed;
            }
            lblBeepVolP.Tag = I18n.DoNotTranslate;
            lblSoundVolP.Tag = I18n.DoNotTranslate;
            lblTtsVolP.Tag = I18n.DoNotTranslate;
            lblSoundRepV.Tag = I18n.DoNotTranslate;
            lblTtsRepV.Tag = I18n.DoNotTranslate;
            btnUiFont.Tag = I18n.DoNotTranslate;
            RestoredSavedDimensions();
            FitSubstitutionColumns();
            dgvSubstitutions.FontChanged += (sender, e) => FitSubstitutionColumns();
            Shown += (sender, e) => FitSubstitutionColumns();
            lblHeader.Text = btnStartup.Text;
            FormClosing += ConfigurationForm2_FormClosing;
            SetShortcutTooltips();
        }

        private void Mb_CheckedChanged(object sender, EventArgs e)
        {
            MenuButton mb = (MenuButton)sender;
            lblHeader.Text = mb.Text;
            mb.TabControl.SelectedTab = mb.TabControl.TabPages[mb.TabNumber];
        }

        private void ConfigurationForm2_Shown(object sender, EventArgs e)
        {
            cbxAutosaveConfig_CheckedChanged(null, null);
            RefreshCacheStates();
            plug._ep.OnStatusChange += _ep_OnStatusChange;
            _ep_OnStatusChange(plug._ep.Status, plug._ep.StatusDescription);
            btnEndpointHistUpdate_Click(null, null);
        }

        private void ConfigurationForm2_FormClosing(object sender, FormClosingEventArgs e)
        {
            plug._ep.OnStatusChange -= _ep_OnStatusChange;
        }

        internal void SettingsFromConfiguration(Configuration cfg)
        {
            cfg = cfg ?? new Configuration();
            chkUseSimulatedBeep.Checked = cfg.UseSimulatedBeep;
            trbBeepVolume.Value = cfg.SimulatedBeepVolume;
            trbSoundVolume.Value = cfg.SfxVolumeAdjustment;
            trbTtsVolume.Value = cfg.TtsVolumeAdjustment;
            trbSoundRepetition.Value = cfg.SoundRepCooldown;
            trbTtsRepetition.Value = cfg.TtsRepCooldown;
            cbxLoggingLevel.SelectedIndex = (int)cfg.DebugLevel;
            nudLogLimitError.Value = Math.Max(1000, cfg.LogLimitError);
            nudLogLimitWarning.Value = Math.Max(1000, cfg.LogLimitWarning);
            nudLogLimitCustom.Value = Math.Max(1000, cfg.LogLimitCustom);
            nudLogLimitCustom2.Value = Math.Max(1000, cfg.LogLimitCustom2);
            nudLogLimitInfo.Value = Math.Max(1000, cfg.LogLimitInfo);
            nudLogLimitVerbose.Value = Math.Max(1000, cfg.LogLimitVerbose);
            cbxSoundMethod.SelectedIndex = (int)cfg.SoundMethod;
            cbxTtsMethod.SelectedIndex = (int)cfg.TtsMethod;
            txtSoundPath.Text = cfg.SoundExternalApp;
            txtSoundPathArgs.Text = cfg.SoundExternalAppArgs;
            txtTtsPath.Text = cfg.TtsExternalApp;
            txtTtsPathArgs.Text = cfg.TtsExternalAppArgs;
            chkShortcutEnableTemplates.Checked = cfg.EnableShortcutTemplates;
            chkShortcutUseAbbrevInTemplates.Checked = cfg.UseAbbrevInTemplates;
            chkShortcutWrapTextWhenSelected.Checked = cfg.WrapTextWhenSelected;            
            cbxDevMode.Checked = cfg.DeveloperMode;
            cbxAutoComplete.Checked = cfg.AutoComplete;
            chkWelcome.Checked = cfg.ShowWelcome;
            chkWarnAdmin.Checked = cfg.WarnAdmin;
            cbxTestIgnoreConditions.Checked = cfg.TestIgnoreConditionsByDefault;
            cbxActionAsync.Checked = cfg.ActionAsyncByDefault;
            chkUpdates.Checked = cfg.UpdateNotifications == Configuration.UpdateNotificationsEnum.Yes;
            nudUpdateInterval.Value = cfg.UpdateInterval;
            cbxUpdateMethod.SelectedIndex = (int)cfg.UpdateCheckMethod;
            txtUpdateChannelUrl.Text = cfg.UpdateExternalChannelUrl;
            chkLogNormalEvents.Checked = cfg.LogNormalEvents;
            chkLogVariableExpansions.Checked = cfg.LogVariableExpansions;
            chkFfxivLogNetwork.Checked = cfg.FfxivLogNetwork;
            cbxEnableHwAccel.Checked = cfg.UseScarborough;
            txtMonitorWindow.Text = cfg.WindowToMonitor;
            nudCacheImageExpiry.Value = cfg.CacheImageExpiry;
            nudCacheSoundExpiry.Value = cfg.CacheSoundExpiry;
            nudCacheJsonExpiry.Value = cfg.CacheJsonExpiry;
            nudCacheRepoExpiry.Value = cfg.CacheRepoExpiry;
            nudCacheFileExpiry.Value = cfg.CacheFileExpiry;
            // Keep rule edits local until the configuration dialog is accepted.
            subs = CopySubstitutions(cfg.Substitutions);
            subs.Sort();
            RefreshSubstitutionView();
            cbxAutosaveConfig.Checked = cfg.AutosaveEnabled;
            nudAutosaveMinutes.Value = cfg.AutosaveInterval;
            txtEndpoint.Text = cfg.HttpEndpoint;
            chkEndpointStartup.Checked = cfg.StartEndpointOnLaunch;
            chkEndpointLog.Checked = cfg.LogEndpoint;
            cbxTriggerTemplate.Checked = cfg.UseTemplateTrigger;
            cfg.TemplateTrigger.CopySettingsTo(template);
            SecuritySettingsFromConfiguration(cfg);
            SetupConsts(plug.Config.Constants);
            if (cfg.StartupTriggerType == Configuration.StartupTriggerTypeEnum.Trigger)
            {
                TreeNode tn = plug.LocateNodeHostingTriggerId(trvTrigger.Nodes[0], cfg.StartupTriggerId, null);
                if (tn != null)
                {
                    tn.EnsureVisible();
                    trvTrigger.SelectedNode = tn;
                    trvTrigger.Update();
                }
            }
            if (cfg.StartupTriggerType == Configuration.StartupTriggerTypeEnum.Folder)
            {
                TreeNode tn = plug.LocateNodeHostingFolderId(trvTrigger.Nodes[0], cfg.StartupTriggerId, null);
                if (tn != null)
                {
                    tn.EnsureVisible();
                    trvTrigger.SelectedNode = tn;
                    trvTrigger.Update();
                }
            }
            FontInfoContainer fic = new FontInfoContainer();
            if (cfg.UiFontName == null || cfg.UiFontName == "")
            {
                fic.Name = Font.Name;
                fic.Size = Font.SizeInPoints;
                fic.Effect = ActionOverlayText.EffectEnum.None;
            }
            else
            {
                fic.Name = cfg.UiFontName;
                fic.Size = cfg.UiFontSize;
                fic.Effect = cfg.UiFontEffect;
            }
            txtUiFontDesc.Tag = fic;
            cbxUiFontDefault.Checked = cfg.UiFontDefault;
            UpdateFontDescription();
        }

        internal void SettingsToConfiguration(Configuration cfg)
        {
            cfg.UseSimulatedBeep = chkUseSimulatedBeep.Checked;
            cfg.SimulatedBeepVolume = trbBeepVolume.Value;
            cfg.SfxVolumeAdjustment = trbSoundVolume.Value;
            cfg.TtsVolumeAdjustment = trbTtsVolume.Value;
            cfg.SoundRepCooldown = trbSoundRepetition.Value;
            cfg.TtsRepCooldown = trbTtsRepetition.Value;
            cfg.DebugLevel = (RealPlugin.DebugLevelEnum)cbxLoggingLevel.SelectedIndex;
            cfg.LogLimitError = (int)nudLogLimitError.Value;
            cfg.LogLimitWarning = (int)nudLogLimitWarning.Value;
            cfg.LogLimitCustom = (int)nudLogLimitCustom.Value;
            cfg.LogLimitCustom2 = (int)nudLogLimitCustom2.Value;
            cfg.LogLimitInfo = (int)nudLogLimitInfo.Value;
            cfg.LogLimitVerbose = (int)nudLogLimitVerbose.Value;
            cfg.SoundMethod = (Configuration.AudioRoutingMethodEnum)cbxSoundMethod.SelectedIndex;
            cfg.TtsMethod = (Configuration.AudioRoutingMethodEnum)cbxTtsMethod.SelectedIndex;
            cfg.SoundExternalApp = txtSoundPath.Text;
            cfg.SoundExternalAppArgs = txtSoundPathArgs.Text;
            cfg.TtsExternalApp = txtTtsPath.Text;
            cfg.TtsExternalAppArgs = txtTtsPathArgs.Text;
            cfg.EnableShortcutTemplates = chkShortcutEnableTemplates.Checked;
            cfg.UseAbbrevInTemplates = chkShortcutUseAbbrevInTemplates.Checked;
            cfg.WrapTextWhenSelected = chkShortcutWrapTextWhenSelected.Checked;                        
            cfg.ShowWelcome = chkWelcome.Checked;
            cfg.WarnAdmin = chkWarnAdmin.Checked;
            cfg.TestIgnoreConditionsByDefault = cbxTestIgnoreConditions.Checked;
            cfg.ActionAsyncByDefault = cbxActionAsync.Checked;
            cfg.LogNormalEvents = chkLogNormalEvents.Checked;
            cfg.LogVariableExpansions = chkLogVariableExpansions.Checked;
            cfg.FfxivLogNetwork = chkFfxivLogNetwork.Checked;
            cfg.DeveloperMode = cbxDevMode.Checked;
            cfg.AutoComplete = cbxAutoComplete.Checked;
            cfg.UseScarborough = cbxEnableHwAccel.Checked;
            cfg.WindowToMonitor = txtMonitorWindow.Text;
            cfg.CacheImageExpiry = (int)nudCacheImageExpiry.Value;
            cfg.CacheSoundExpiry = (int)nudCacheSoundExpiry.Value;
            cfg.CacheJsonExpiry = (int)nudCacheJsonExpiry.Value;
            cfg.CacheRepoExpiry = (int)nudCacheRepoExpiry.Value;
            cfg.CacheFileExpiry = (int)nudCacheFileExpiry.Value;
            cfg.AutosaveEnabled = cbxAutosaveConfig.Checked;
            cfg.AutosaveInterval = (int)nudAutosaveMinutes.Value;
            cfg.HttpEndpoint = txtEndpoint.Text;
            cfg.StartEndpointOnLaunch = chkEndpointStartup.Checked;
            cfg.LogEndpoint = chkEndpointLog.Checked;
            cfg.UseTemplateTrigger = cbxTriggerTemplate.Checked;
            template.CopySettingsTo(cfg.TemplateTrigger);
            cfg.UpdateNotifications = chkUpdates.Checked ? Configuration.UpdateNotificationsEnum.Yes : Configuration.UpdateNotificationsEnum.No;
            cfg.UpdateInterval = (int)nudUpdateInterval.Value;
            cfg.UpdateCheckMethod = (Configuration.UpdateCheckMethodEnum)cbxUpdateMethod.SelectedIndex;
            cfg.UpdateExternalChannelUrl = txtUpdateChannelUrl.Text;
            TreeNode tn = trvTrigger.SelectedNode;
            if (tn != null)
            {
                if (tn.Tag is Trigger t)
                {
                    cfg.StartupTriggerId = t.Id;
                    cfg.StartupTriggerType = Configuration.StartupTriggerTypeEnum.Trigger;
                }
                else if (tn.Tag is Folder f)
                {
                    cfg.StartupTriggerId = f.Id;
                    cfg.StartupTriggerType = Configuration.StartupTriggerTypeEnum.Folder;
                }
            }
            else
            {
                cfg.StartupTriggerId = Guid.Empty;
            }
            cfg.Substitutions.Clear();
            cfg.Substitutions.AddRange(subs);
            SecuritySettingsToConfiguration(cfg);
            lock (plug.Config.Constants)
            {
                plug.Config.Constants.Clear();
                foreach (KeyValuePair<string, VariableScalar> kp in consts)
                {
                    plug.Config.Constants[kp.Key] = kp.Value;
                }
            }
            FontInfoContainer fic = (FontInfoContainer)txtUiFontDesc.Tag;
            cfg.UiFontDefault = cbxUiFontDefault.Checked;
            cfg.UiFontName = fic.Name;
            cfg.UiFontSize = fic.Size;
            cfg.UiFontEffect = fic.Effect;
        }

        #region Startup

        private void trvTrigger_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Tag is Folder)
            {
                e.Node.ImageIndex = (int)CustomControls.UserInterface.GetImageIndexForClosedFolder((Folder)e.Node.Tag);
                e.Node.SelectedImageIndex = e.Node.ImageIndex;
            }
        }

        private void trvTrigger_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Tag is Folder)
            {
                e.Node.ImageIndex = (int)CustomControls.UserInterface.GetImageIndexForOpenFolder((Folder)e.Node.Tag);
                e.Node.SelectedImageIndex = e.Node.ImageIndex;
            }
        }

        private void trvTrigger_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node == trvTrigger.Nodes[0])
            {
                e.Cancel = true;
            }
        }

        private void ctxStartupTrigger_Opening(object sender, CancelEventArgs e)
        {
            ctxClearSelection.Enabled = (trvTrigger.SelectedNode != null);
        }

        private void clearSelectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            trvTrigger.SelectedNode = null;
            btnClearSelection.Enabled = false;
            lblFolderReminder.Visible = false;
        }

        private void trvTrigger_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (trvTrigger.SelectedNode != null)
            {
                if (trvTrigger.SelectedNode.Tag is Folder)
                {
                    lblFolderReminder.Visible = true;
                }
                else
                {
                    lblFolderReminder.Visible = false;
                }
                btnClearSelection.Enabled = true;
            }
            else
            {
                btnClearSelection.Enabled = false;
            }
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            clearSelectionToolStripMenuItem_Click(sender, e);
        }

        #endregion

        #region User interface

        private void cbxUiFontDefault_CheckedChanged(object sender, EventArgs e)
        {
            lblUiFont.Enabled = (cbxUiFontDefault.Checked == false);
            btnUiFont.Enabled = lblUiFont.Enabled;
            txtUiFontDesc.Enabled = lblUiFont.Enabled;
        }

        private void btnUiFont_Click(object sender, EventArgs e)
        {
            FontInfoContainer fic = (FontInfoContainer)txtUiFontDesc.Tag;
            FontStyle fs = FontStyle.Regular;
            if ((fic.Effect & ActionOverlayText.EffectEnum.Bold) != 0)
            {
                fs |= FontStyle.Bold;
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Italic) != 0)
            {
                fs |= FontStyle.Italic;
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Underline) != 0)
            {
                fs |= FontStyle.Underline;
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Strikeout) != 0)
            {
                fs |= FontStyle.Strikeout;
            }
            if (fic.Size < 1)
            {
                fic.Size = 1;
            }
            using (Font fx = new Font(fic.Name, fic.Size, fs, GraphicsUnit.Point))
            {
                dlgUiFont.Font = fx;
                switch (dlgUiFont.ShowDialog())
                {
                    case DialogResult.OK:
                        {
                            fic.Name = dlgUiFont.Font.Name;
                            fic.Size = dlgUiFont.Font.SizeInPoints;
                            ActionOverlayText.EffectEnum ef = ActionOverlayText.EffectEnum.None;
                            if (dlgUiFont.Font.Bold == true)
                            {
                                ef |= ActionOverlayText.EffectEnum.Bold;
                            }
                            if (dlgUiFont.Font.Italic == true)
                            {
                                ef |= ActionOverlayText.EffectEnum.Italic;
                            }
                            if (dlgUiFont.Font.Strikeout == true)
                            {
                                ef |= ActionOverlayText.EffectEnum.Strikeout;
                            }
                            if (dlgUiFont.Font.Underline == true)
                            {
                                ef |= ActionOverlayText.EffectEnum.Underline;
                            }
                            fic.Effect = ef;
                            UpdateFontDescription();
                        }
                        break;
                }
            }
        }

        private void UpdateFontDescription()
        {
            FontInfoContainer fic = (FontInfoContainer)txtUiFontDesc.Tag;
            string desc = fic.Name + ", " + fic.Size + I18n.Translate("internal/ActionForm/textptunit", "pt");
            List<string> ex = new List<string>();
            if ((fic.Effect & ActionOverlayText.EffectEnum.Bold) != 0)
            {
                ex.Add(I18n.Translate("internal/ActionForm/textbold", "bold"));
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Italic) != 0)
            {
                ex.Add(I18n.Translate("internal/ActionForm/textitalic", "italic"));
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Underline) != 0)
            {
                ex.Add(I18n.Translate("internal/ActionForm/textunderline", "underline"));
            }
            if ((fic.Effect & ActionOverlayText.EffectEnum.Strikeout) != 0)
            {
                ex.Add(I18n.Translate("internal/ActionForm/textstrikeout", "strikeout"));
            }
            if (ex.Count > 0)
            {
                desc += " (" + string.Join(", ", ex) + ")";
            }
            txtUiFontDesc.Text = desc;
        }

        #endregion

        #region Audio

        private void trbBeepVolume_Scroll(object sender, EventArgs e)
        {
            lblBeepVolP.Text = trbBeepVolume.Value + "%";
        }

        private void trbBeepVolume_ValueChanged(object sender, EventArgs e)
        {
            trbBeepVolume_Scroll(null, null);
        }

        private void trbSoundVolume_Scroll(object sender, EventArgs e)
        {
            lblSoundVolP.Text = trbSoundVolume.Value + "%";
        }

        private void trbSoundVolume_ValueChanged(object sender, EventArgs e)
        {
            trbSoundVolume_Scroll(null, null);
        }

        private void trbTtsVolume_Scroll(object sender, EventArgs e)
        {
            lblTtsVolP.Text = trbSoundVolume.Value + "%";
        }

        private void trbTtsVolume_ValueChanged(object sender, EventArgs e)
        {
            trbTtsVolume_Scroll(null, null);
        }

        private void trbTtsRepetition_ValueChanged(object sender, EventArgs e)
        {
            trbTtsRepetition_Scroll(null, null);
        }

        private void trbTtsRepetition_Scroll(object sender, EventArgs e)
        {
            lblTtsRepV.Text = trbTtsRepetition.Value + " ms";
        }

        private void trbSoundRepetition_ValueChanged(object sender, EventArgs e)
        {
            trbSoundRepetition_Scroll(null, null);
        }

        private void trbSoundRepetition_Scroll(object sender, EventArgs e)
        {
            lblSoundRepV.Text = trbSoundRepetition.Value + " ms";
        }

        private void chkUseSimulatedBeep_CheckedChanged(object sender, EventArgs e)
        {
            var enabled = chkUseSimulatedBeep.Checked;
            lblBeepVolume.Enabled = enabled;
            trbBeepVolume.Enabled = enabled;
            lblBeepVolP.Enabled = enabled;
        }

        private void cbxSoundMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblSoundVolume.Enabled = (cbxSoundMethod.SelectedIndex != 0);
            trbSoundVolume.Enabled = lblSoundVolume.Enabled;
            lblSoundVolP.Enabled = lblSoundVolume.Enabled;
            lblSoundPath.Enabled = (cbxSoundMethod.SelectedIndex == 3);
            lblExternalSoundWarn.Visible = lblSoundPath.Enabled;
            txtSoundPath.Enabled = lblSoundPath.Enabled;
            btnSoundPath.Enabled = lblSoundPath.Enabled;
            lblSoundPathArgs.Enabled = lblSoundPath.Enabled;
            txtSoundPathArgs.Enabled = lblSoundPath.Enabled;
        }

        private void cbxTtsMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblTtsVolume.Enabled = (cbxTtsMethod.SelectedIndex != 0);
            trbTtsVolume.Enabled = lblTtsVolume.Enabled;
            lblTtsVolP.Enabled = lblTtsVolume.Enabled;
            lblActTtsWarn.Visible = (cbxTtsMethod.SelectedIndex == 2);
            lblTtsPath.Enabled = (cbxTtsMethod.SelectedIndex == 3);
            lblExternalTtsWarn.Visible = lblTtsPath.Enabled;
            txtTtsPath.Enabled = lblTtsPath.Enabled;
            btnTtsPath.Enabled = lblTtsPath.Enabled;
            lblTtsPathArgs.Enabled = lblTtsPath.Enabled;
            txtTtsPathArgs.Enabled = lblTtsPath.Enabled;
        }

        private void btnBeepTest_Click(object sender, EventArgs e)
        {
            var frequency = 1046.5; // C6
            var beepLength = 200;
            var volume = trbBeepVolume.Value / 100.0;
            var useSimulatedBeep = chkUseSimulatedBeep.Checked;
            Core.Actions.ActionBeep.Beep(frequency, beepLength, volume, useSimulatedBeep);
        }

        #endregion

        #region Endpoint

        private void _ep_OnStatusChange(Endpoint.StatusEnum newStatus, string statusDesc)
        {
            if (txtEndpointStatus.InvokeRequired == true)
            {
                txtEndpointStatus.Invoke(new Endpoint.StatusChangeDelegate(_ep_OnStatusChange), newStatus, statusDesc);
                return;
            }
            txtEndpointStatus.Text = "(" + newStatus + ") " + statusDesc;
            switch (newStatus)
            {
                case Endpoint.StatusEnum.Stopping:
                case Endpoint.StatusEnum.Starting:
                    btnEndpointStart.Enabled = false;
                    btnEndpointStop.Enabled = false;
                    lblEndpoint.Enabled = false;
                    txtEndpoint.Enabled = false;
                    break;
                case Endpoint.StatusEnum.Stopped:
                    btnEndpointStart.Enabled = true;
                    btnEndpointStop.Enabled = false;
                    lblEndpoint.Enabled = true;
                    txtEndpoint.Enabled = true;
                    break;
                case Endpoint.StatusEnum.Started:
                    btnEndpointStart.Enabled = false;
                    btnEndpointStop.Enabled = true;
                    lblEndpoint.Enabled = false;
                    txtEndpoint.Enabled = false;
                    break;
            }
        }

        private void btnEndpointHistUpdate_Click(object sender, EventArgs e)
        {
            tlsEndpointHistoryCount.Text = plug._ep.ReceivedTelegrams.ToString();
            lock (teleHistory)
            {
                teleHistory.Clear();
                lock (plug._ep.teleHistory)
                {
                    teleHistory.AddRange(plug._ep.teleHistory);
                }
                dgvEndpointHistory.RowCount = teleHistory.Count;
            }
            dgvEndpointHistory.Invalidate();
        }

        private void btnEndpointStart_Click(object sender, EventArgs e)
        {
            plug._ep.Start();
        }

        private void btnEndpointStop_Click(object sender, EventArgs e)
        {
            plug._ep.Stop();
        }

        private void dgvEndpointHistory_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            Tuple<DateTime, string> t;
            lock (teleHistory)
            {
                if (e.RowIndex >= teleHistory.Count)
                {
                    e.Value = "";
                    return;
                }
                t = teleHistory[teleHistory.Count - 1 - e.RowIndex];
            }
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = t.Item1;
                    break;
                case 1:
                    e.Value = t.Item2;
                    break;
            }
        }

        #endregion


        #region Caching

        private void RefreshCacheStates()
        {
            RefreshImageCacheState();
            RefreshSoundCacheState();
            RefreshJsonCacheState();
            RefreshRepoCacheState();
            RefreshFileCacheState();
        }

        private void RefreshImageCacheState()
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRemoteImages");
            RefreshCacheState(path, txtCacheImageCount, txtCacheImageSize, btnCacheImageClear, btnCacheImageBrowse);
        }

        private void RefreshSoundCacheState()
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRemoteSounds");
            RefreshCacheState(path, txtCacheSoundCount, txtCacheSoundSize, btnCacheSoundClear, btnCacheSoundBrowse);
        }

        private void RefreshJsonCacheState()
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryJsonCache");
            RefreshCacheState(path, txtCacheJsonCount, txtCacheJsonSize, btnCacheJsonClear, btnCacheJsonBrowse);
        }

        private void RefreshRepoCacheState()
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRepoBackups");
            RefreshCacheState(path, txtCacheRepoCount, txtCacheRepoSize, btnCacheRepoClear, btnCacheRepoBrowse);
        }

        private void RefreshFileCacheState()
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryFileCache");
            RefreshCacheState(path, txtCacheFileCount, txtCacheFileSize, btnCacheFileClear, btnCacheFileBrowse);
        }

        private void RefreshCacheState(string path, TextBox count, TextBox size, Button clear, Button browse)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            if (di.Exists == true)
            {
                FileInfo[] fis = di.GetFiles();
                long totalSize = 0;
                foreach (FileInfo fi in fis)
                {
                    totalSize += fi.Length;
                }
                count.Text = fis.Length.ToString();
                size.Text = totalSize.ToString();
                clear.Enabled = (fis.Length > 0);
                browse.Enabled = true;
            }
            else
            {
                count.Text = "0";
                size.Text = "0";
                clear.Enabled = false;
                browse.Enabled = false;
            }
        }

        private void btnCacheImageClear_Click(object sender, EventArgs e)
        {
            if (plug.ClearCache("TriggernometryRemoteImages", 0) > 0)
            {
                RefreshImageCacheState();
            }
        }

        private void btnCacheSoundClear_Click(object sender, EventArgs e)
        {
            if (plug.ClearCache("TriggernometryRemoteSounds", 0) > 0)
            {
                RefreshSoundCacheState();
            }
        }

        private void btnCacheJsonClear_Click(object sender, EventArgs e)
        {
            if (plug.ClearCache("TriggernometryJsonCache", 0) > 0)
            {
                RefreshJsonCacheState();
            }
        }

        private void btnCacheRepoClear_Click(object sender, EventArgs e)
        {
            if (plug.ClearCache("TriggernometryRepoBackups", 0) > 0)
            {
                RefreshRepoCacheState();
            }
        }

        private void btnCacheFileClear_Click(object sender, EventArgs e)
        {
            if (plug.ClearCache("TriggernometryFileCache", 0) > 0)
            {
                RefreshFileCacheState();
            }
        }

        private void btnCacheImageBrowse_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRemoteImages");
            if (Directory.Exists(path) == true)
            {
                Process.Start("explorer.exe", path);
            }
        }

        private void btnCacheSoundBrowse_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRemoteSounds");
            if (Directory.Exists(path) == true)
            {
                Process.Start("explorer.exe", path);
            }
        }

        private void btnCacheJsonBrowse_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryJsonCache");
            if (Directory.Exists(path) == true)
            {
                Process.Start("explorer.exe", path);
            }
        }

        private void btnCacheRepoBrowse_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryRepoBackups");
            if (Directory.Exists(path) == true)
            {
                Process.Start("explorer.exe", path);
            }
        }

        private void btnCacheFileBrowse_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(plug.ConfigPath, "TriggernometryFileCache");
            if (Directory.Exists(path) == true)
            {
                Process.Start("explorer.exe", path);
            }
        }

        #endregion

        #region Shortcuts

        private void SetShortcutTooltips()
        {
            string tip = I18n.Translate("internal/ConfigurationForm/tipShortcutEnableTemplates", "Allow to input ${{...}} expressions with shortcuts.") + "\n\n" +
                "Ctrl + Shift + 4: ${}\n" +
                "Ctrl + Shift + V/L/T/D: ${v/l/t/d:}\n" +
                "Ctrl + Shift + P, V/L/T/D: ${pv/pl/pt/pd:}\n" +
                "Ctrl + Shift + N: ${n:}\n" +
                "Ctrl + Shift + F: ${f::}\n" +
                "Ctrl + Shift + I: ${if: ? : }\n" +
                "Ctrl + Shift + E: ${_entity[].}\n" +
                "Ctrl + Shift + M: ${_me.id}\n" +
                "Ctrl + Shift + A: " + I18n.Translate("internal/ConfigurationForm/tipShortcutCtrlShiftA", "Select the next outer layer of brackets");
            toolTipSettings.SetToolTip(chkShortcutEnableTemplates, tip);
            toolTipSettings.SetToolTip(lblShortcutEnableTemplates, tip);

            tip = I18n.Translate("internal/ConfigurationForm/tipShortcutUseAbbrevInTemplates", "Use abbreviations in the template expressions instead of the full name:") + "\n\n" +
                "${var/lvar/tvar/dvar:} => ${v/l/t/d:}\n" +
                "${pvar/plvar/ptvar/pdvar:} => ${pv/pl/pt/pd:}\n" +
                "${numeric:} => ${n:}\n" +
                "${func:} => ${f:}\n" +
                "${_ffxiventity[].} => ${_entity[].}\n" +
                "${_ffxiventity[${_ffxivplayer}].id} => ${_me.id}";
            toolTipSettings.SetToolTip(chkShortcutUseAbbrevInTemplates, tip);
            toolTipSettings.SetToolTip(lblShortcutUseAbbrevInTemplates, tip);

            tip = I18n.Translate("internal/ConfigurationForm/tipShortcutWrapTextWhenSelected",
                "If any text is selected when using the shortcut, \nwrap the text in the template expression, \ninstead of replacing it with an empty template expression.\n\n" +
                "For example, you can select the expression \"1 + 1\" and press Ctrl + Shift + N, \nthen you will get \"${{n: 1 + 1}}\".");
            toolTipSettings.SetToolTip(chkShortcutWrapTextWhenSelected, tip);
            toolTipSettings.SetToolTip(lblShortcutWrapTextWhenSelected, tip);
        }

        #endregion

        #region Constants

        private Variable OpenVariableEditor(Variable v, ref string name, bool isNew)
        {
            using (VariableEditorForm vef = new VariableEditorForm())
            {
                vef.VariableName = name;
                vef.VariableToEdit = v.Duplicate();
                vef.IsNew = isNew;
                if (vef.ShowDialog() == DialogResult.OK)
                {
                    name = vef.VariableName;
                    vef.VariableToEdit.LastChanged = DateTime.Now;
                    vef.VariableToEdit.LastChanger = I18n.Translate("internal/VariableForm/variableeditortag", "Variable editor");
                    return vef.VariableToEdit;
                }
            }
            return null;
        }

        private void SetupConsts(SerializableDictionary<string, VariableScalar> constants)
        {
            Configuration dummy = new Configuration();
            foreach (KeyValuePair<string, VariableScalar> kp in dummy.Constants)
            {
                consts[kp.Key] = new VariableScalar() { Value = kp.Value.Value, LastChanged = kp.Value.LastChanged, LastChanger = kp.Value.LastChanger };
            }
            foreach (KeyValuePair<string, VariableScalar> kp in constants ?? new SerializableDictionary<string, VariableScalar>())
            {
                consts[kp.Key] = new VariableScalar() { Value = kp.Value.Value, LastChanged = kp.Value.LastChanged, LastChanger = kp.Value.LastChanger };
            }
            RefreshConsts();
        }

        private void RefreshConsts()
        {
            dgvConstVariables.RowCount = consts.Count;
            Refresh();
        }

        private void btnConstAdd_Click(object sender, EventArgs e)
        {
            VariableScalar v = new VariableScalar();
            string varname = "";
            v = (VariableScalar)OpenVariableEditor(v, ref varname, true);
            if (v != null)
            {
                consts[varname] = v;
                RefreshConsts();
            }
        }

        private void btnConstEdit_Click(object sender, EventArgs e)
        {
            string varname = "";
            foreach (DataGridViewRow r in dgvConstVariables.SelectedRows)
            {
                varname = r.Cells[0].Value.ToString();
            }
            VariableScalar v = null;
            if (consts.ContainsKey(varname) == true)
            {
                v = consts[varname];
            }
            if (v == null)
            {
                v = new VariableScalar();
            }
            string varname2 = varname;
            v = (VariableScalar)OpenVariableEditor(v, ref varname2, false);
            if (v != null)
            {
                if (varname != varname2)
                {
                    if (consts.ContainsKey(varname) == true)
                    {
                        consts.Remove(varname);
                    }
                }
                consts[varname2] = v;
                RefreshConsts();
            }
        }

        private void btnConstRemove_Click(object sender, EventArgs e)
        {
            string temp;
            if (dgvConstVariables.SelectedRows.Count > 1)
            {
                temp = I18n.Translate("internal/ConfigurationForm/areyousureplural", "Are you sure you want to remove the selected constants?");
            }
            else
            {
                temp = I18n.Translate("internal/ConfigurationForm/areyousuresingular", "Are you sure you want to remove the selected constant?");
            }
            switch (MessageBox.Show(this, temp, I18n.Translate("internal/ConfigurationForm/confirmremoval", "Confirm removal"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                case DialogResult.Yes:
                    List<string> varnames = new List<string>();
                    foreach (DataGridViewRow r in dgvConstVariables.SelectedRows)
                    {
                        varnames.Add(r.Cells[0].Value.ToString());
                    }
                    foreach (string varname in varnames)
                    {
                        if (consts.ContainsKey(varname) == true)
                        {
                            consts.Remove(varname);
                        }
                    }
                    dgvConstVariables.RowCount = consts.Count;
                    dgvConstVariables.ClearSelection();
                    dgvConstVariables.Refresh();
                    break;
            }
        }

        private void dgvConstVariables_SelectionChanged(object sender, EventArgs e)
        {
            btnConstEdit.Enabled = (dgvConstVariables.SelectedRows.Count == 1);
            btnConstRemove.Enabled = (dgvConstVariables.SelectedRows.Count > 0);
        }

        private void dgvConstVariables_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            dgvConstVariables.ClearSelection();
            dgvConstVariables.Rows[e.RowIndex].Selected = true;
            btnConstEdit_Click(sender, null);
        }

        private void dgvConstVariables_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (btnConstRemove.Enabled == true)
                {
                    btnConstRemove_Click(this, null);
                }
            }
        }

        private void dgvConstVariables_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex >= consts.Count)
            {
                return;
            }
            KeyValuePair<string, VariableScalar> kp = consts.ElementAt(e.RowIndex);
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = kp.Key;
                    break;
                case 1:
                    e.Value = kp.Value.Value;
                    break;
            }
        }

        #endregion

        #region Substitutions

        private void dgvSubstitutions_SelectionChanged(object sender, EventArgs e)
        {
            btnSubEdit.Enabled = (dgvSubstitutions.SelectedRows.Count == 1);
            btnSubRemove.Enabled = (dgvSubstitutions.SelectedRows.Count > 0);
        }

        private void dgvSubstitutions_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex >= subsView.Count)
            {
                return;
            }
            Configuration.Substitution sub = subsView[e.RowIndex];
            switch (e.ColumnIndex)
            {
                case 0:
                    e.Value = sub.Enabled;
                    break;
                case 1:
                    e.Value = sub.IsRegex;
                    break;
                case 2:
                    e.Value = sub.SearchFor;
                    break;
                case 3:
                    e.Value = sub.ReplaceWith;
                    break;
                case 4:
                    e.Value = DescribeScope(sub);
                    break;
            }
        }

        /// <summary>
        /// Fixed width with room for header text and button, so that the text is always shown in full.
        /// Measured with the font that is actually drawn, which is only final once the form is shown.
        /// </summary>
        private void FitSubstitutionColumns()
        {
            int HeaderWidth(DataGridViewColumn column) => SubsHeaderSideWidth + SubsHeaderTextMargin + 2
                + TextRenderer.MeasureText(column.HeaderText, column.HeaderCell.InheritedStyle.Font, Size.Empty, SubsHeaderTextFlags).Width;

            DataGridViewColumn[] checkBoxColumns = { colSubEnabled, colSubRegex };
            int width = checkBoxColumns.Max(HeaderWidth);
            foreach (DataGridViewColumn column in checkBoxColumns)
            {
                column.ToolTipText = I18n.Translate("internal/ConfigurationForm/subsfilterhint", "Click to filter: all / ticked only / unticked only");
                column.Width = width;
            }
            foreach (DataGridViewColumn column in new[] { colSubSearchFor, colSubReplaceWith, colSubScope })
            {
                column.MinimumWidth = HeaderWidth(column);
            }
            colSubScope.ToolTipText = I18n.Translate("internal/ConfigurationForm/subsscopefilterhint", "Click to choose which scopes are shown");
        }

        private void ToggleSubstitutions(IEnumerable<int> rowIndexes)
        {
            List<Configuration.Substitution> targets = rowIndexes.Where(i => i >= 0 && i < subsView.Count).Select(i => subsView[i]).ToList();
            if (targets.Count == 0)
            {
                return;
            }
            // Mixed selection: enable all first.
            bool enable = targets.Any(sub => !sub.Enabled);
            foreach (Configuration.Substitution sub in targets)
            {
                sub.Enabled = enable;
            }
            btnSubSave.Enabled = true;
            dgvSubstitutions.Invalidate();
        }

        private void dgvSubstitutions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colSubEnabled.Index)
            {
                ToggleSubstitutions(new[] { e.RowIndex });
            }
            else if (e.ColumnIndex == colSubRegex.Index && e.RowIndex >= 0 && e.RowIndex < subsView.Count)
            {
                ToggleSubstitutionRegex(subsView[e.RowIndex]);
            }
        }

        private void ToggleSubstitutionRegex(Configuration.Substitution sub)
        {
            if (!sub.IsRegex)
            {
                try
                {
                    new Regex(sub.SearchFor);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            sub.IsRegex = !sub.IsRegex;
            btnSubSave.Enabled = true;
            dgvSubstitutions.Invalidate();
        }

        private void dgvSubstitutions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < subsView.Count && !subsView[e.RowIndex].Enabled)
            {
                e.CellStyle.ForeColor = SystemColors.GrayText;
            }
        }

        private string DescribeScope(Configuration.Substitution sub)
        {
            List<string> items = new List<string>();
            if ((sub.Scope & Configuration.Substitution.SubstitutionScopeEnum.CaptureGroup) == Configuration.Substitution.SubstitutionScopeEnum.CaptureGroup)
            {
                items.Add(I18n.Translate("internal/ConfigurationForm/subsregexgroup", "capture groups"));
            }
            if ((sub.Scope & Configuration.Substitution.SubstitutionScopeEnum.NumericExpression) == Configuration.Substitution.SubstitutionScopeEnum.NumericExpression)
            {
                items.Add(I18n.Translate("internal/ConfigurationForm/subsnumexpr", "numeric expressions"));
            }
            if ((sub.Scope & Configuration.Substitution.SubstitutionScopeEnum.StringExpression) == Configuration.Substitution.SubstitutionScopeEnum.StringExpression)
            {
                items.Add(I18n.Translate("internal/ConfigurationForm/subsstrexpr", "string expressions"));
            }
            if ((sub.Scope & Configuration.Substitution.SubstitutionScopeEnum.TextToSpeech) == Configuration.Substitution.SubstitutionScopeEnum.TextToSpeech)
            {
                items.Add(I18n.Translate("internal/ConfigurationForm/substts", "text to speech"));
            }
            if (items.Count > 0)
            {
                return Capitalize(string.Join(", ", items));
            }
            else
            {
                return I18n.Translate("internal/ConfigurationForm/subsnone", "None (inactive)");
            }
        }

        private static List<Configuration.Substitution> CopySubstitutions(IEnumerable<Configuration.Substitution> source)
        {
            return source.Select(sub => new Configuration.Substitution
            {
                SearchFor = sub.SearchFor,
                ReplaceWith = sub.ReplaceWith,
                Scope = sub.Scope,
                IsRegex = sub.IsRegex,
                Enabled = sub.Enabled
            }).ToList();
        }

        /// <summary> Applies filter and sorting to the list and selects the given entry. </summary>
        private void RefreshSubstitutionView(Configuration.Substitution selected = null)
        {
            if (selected != null && !MatchesSubstitutionFilter(selected))
            {
                // Never hide an entry that was just added or edited.
                subsFilterEnabled = null;
                subsFilterRegex = null;
                ClearSubstitutionScopeFilter();
            }
            IEnumerable<Configuration.Substitution> view = subs.Where(MatchesSubstitutionFilter);
            if (subsSortColumn != null)
            {
                Func<Configuration.Substitution, string> key = sub =>
                    subsSortColumn == colSubSearchFor ? sub.SearchFor : sub.ReplaceWith;
                view = subsSortDescending
                    ? view.OrderByDescending(key, StringComparer.CurrentCultureIgnoreCase)
                    : view.OrderBy(key, StringComparer.CurrentCultureIgnoreCase);
            }
            subsView = view.ToList();
            dgvSubstitutions.ClearSelection();
            dgvSubstitutions.RowCount = subsView.Count;
            int index = selected == null ? -1 : subsView.IndexOf(selected);
            if (index >= 0)
            {
                dgvSubstitutions.CurrentCell = dgvSubstitutions.Rows[index].Cells[0];
                dgvSubstitutions.Rows[index].Selected = true;
            }
            dgvSubstitutions.Invalidate();
        }

        private bool MatchesSubstitutionFilter(Configuration.Substitution sub)
        {
            return (subsFilterEnabled == null || sub.Enabled == subsFilterEnabled)
                && (subsFilterRegex == null || sub.IsRegex == subsFilterRegex)
                && (!HasSubstitutionScopeFilter || (sub.Scope & subsFilterScopes) != 0 || (subsFilterNoScope && sub.Scope == 0));
        }

        private bool HasSubstitutionScopeFilter => subsFilterScopes != 0 || subsFilterNoScope;

        private void ClearSubstitutionScopeFilter()
        {
            subsFilterScopes = 0;
            subsFilterNoScope = false;
        }

        private bool IsSubstitutionHeaderActive(DataGridViewColumn column)
        {
            return column == colSubEnabled ? subsFilterEnabled != null
                : column == colSubRegex ? subsFilterRegex != null
                : column == colSubScope ? HasSubstitutionScopeFilter
                : column == subsSortColumn;
        }

        /// <summary> all -> ticked only -> unticked only -> all </summary>
        private static bool? NextFilter(bool? filter)
        {
            return filter == null ? true : filter == true ? false : (bool?)null;
        }

        private void dgvSubstitutions_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            DataGridViewColumn column = dgvSubstitutions.Columns[e.ColumnIndex];
            bool clear = IsOnSubstitutionClearButton(column, e.X);
            if (column == colSubEnabled)
            {
                subsFilterEnabled = clear ? null : NextFilter(subsFilterEnabled);
            }
            else if (column == colSubRegex)
            {
                subsFilterRegex = clear ? null : NextFilter(subsFilterRegex);
            }
            else if (column == colSubScope)
            {
                if (!clear)
                {
                    ShowSubstitutionScopeMenu();
                    return;
                }
                ClearSubstitutionScopeFilter();
            }
            else if (clear)
            {
                subsSortColumn = null;
            }
            else
            {
                subsSortDescending = column == subsSortColumn && !subsSortDescending;
                subsSortColumn = column;
            }
            RefreshSubstitutionView();
        }

        /// <summary> Shows entries with at least one of the ticked scopes; nothing ticked = no filter. </summary>
        private void ShowSubstitutionScopeMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            foreach (Configuration.Substitution.SubstitutionScopeEnum scope in Enum.GetValues(typeof(Configuration.Substitution.SubstitutionScopeEnum)))
            {
                AddSubstitutionScopeItem(menu, scope, (subsFilterScopes & scope) != 0, () => subsFilterScopes ^= scope);
            }
            AddSubstitutionScopeItem(menu, 0, subsFilterNoScope, () => subsFilterNoScope = !subsFilterNoScope);
            // Stay open, so that several scopes can be ticked.
            menu.Closing += (sender, e) => e.Cancel = e.CloseReason == ToolStripDropDownCloseReason.ItemClicked;
            menu.Closed += (sender, e) => BeginInvoke(new System.Action(menu.Dispose));
            Rectangle header = dgvSubstitutions.GetCellDisplayRectangle(colSubScope.Index, -1, true);
            menu.Show(dgvSubstitutions, header.Left, header.Bottom);
        }

        private void AddSubstitutionScopeItem(ContextMenuStrip menu, Configuration.Substitution.SubstitutionScopeEnum scope, bool ticked, System.Action toggle)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(DescribeScope(new Configuration.Substitution { Scope = scope }))
            {
                Checked = ticked,
                CheckOnClick = true
            };
            item.Click += (sender, e) =>
            {
                toggle();
                RefreshSubstitutionView();
            };
            menu.Items.Add(item);
        }

        private bool IsOnSubstitutionClearButton(DataGridViewColumn column, int x)
        {
            return IsSubstitutionHeaderActive(column) && x >= column.Width - SubsHeaderSideWidth;
        }

        private void SetSubstitutionHotClearButton(int columnIndex)
        {
            if (subsHotClearColumn == columnIndex)
            {
                return;
            }
            int previous = subsHotClearColumn;
            subsHotClearColumn = columnIndex;
            foreach (int index in new[] { previous, columnIndex })
            {
                if (index >= 0)
                {
                    dgvSubstitutions.InvalidateCell(index, -1);
                }
            }
        }

        private void dgvSubstitutions_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            bool hot = e.RowIndex == -1 && e.ColumnIndex >= 0 && IsOnSubstitutionClearButton(dgvSubstitutions.Columns[e.ColumnIndex], e.X);
            SetSubstitutionHotClearButton(hot ? e.ColumnIndex : -1);
        }

        private void dgvSubstitutions_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            SetSubstitutionHotClearButton(-1);
        }

        /// <summary>
        /// Header text on the left and, while filtered or sorted, a button with the filter / sort icon on the right.
        /// Under the mouse the button becomes a red x; clicking it removes the filter / sorting of its column.
        /// </summary>
        private void dgvSubstitutions_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0)
            {
                return;
            }
            DataGridViewColumn column = dgvSubstitutions.Columns[e.ColumnIndex];
            bool active = IsSubstitutionHeaderActive(column);
            Rectangle bounds = e.CellBounds;
            e.Paint(bounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

            Size text = TextRenderer.MeasureText(e.Graphics, column.HeaderText, e.CellStyle.Font, Size.Empty, SubsHeaderTextFlags);
            TextRenderer.DrawText(e.Graphics, column.HeaderText, e.CellStyle.Font,
                new Point(bounds.Left + SubsHeaderTextMargin, bounds.Top + (bounds.Height - text.Height) / 2), e.CellStyle.ForeColor, SubsHeaderTextFlags);
            if (active)
            {
                Rectangle button = new Rectangle(
                    bounds.Right - SubsHeaderSideWidth + 1,
                    bounds.Top + (bounds.Height - SubsHeaderButtonSize) / 2,
                    SubsHeaderButtonSize, SubsHeaderButtonSize);
                if (subsHotClearColumn == e.ColumnIndex)
                {
                    e.Graphics.DrawImage(subsClearIcon, button);
                }
                else
                {
                    ButtonRenderer.DrawButton(e.Graphics, button, System.Windows.Forms.VisualStyles.PushButtonState.Normal);
                    int iconLeft = button.Left + (SubsHeaderButtonSize - SubsHeaderIconSize) / 2;
                    int iconTop = button.Top + (SubsHeaderButtonSize - SubsHeaderIconSize) / 2;
                    bool untickedOnly = column == colSubEnabled && subsFilterEnabled == false || column == colSubRegex && subsFilterRegex == false;
                    Point[] icon = column == subsSortColumn ? SortArrow(iconLeft, iconTop, subsSortDescending) : Funnel(iconLeft, iconTop);
                    if (!untickedOnly)
                    {
                        e.Graphics.FillPolygon(SystemBrushes.Highlight, icon);
                    }
                    e.Graphics.DrawPolygon(SystemPens.Highlight, icon);
                }
            }
            e.Handled = true;
        }

        private static Point[] Funnel(int x, int y)
        {
            return new[]
            {
                new Point(x, y), new Point(x + 8, y), new Point(x + 5, y + 4),
                new Point(x + 5, y + 8), new Point(x + 3, y + 8), new Point(x + 3, y + 4)
            };
        }

        private static Point[] SortArrow(int x, int y, bool descending)
        {
            return descending
                ? new[] { new Point(x, y + 2), new Point(x + 8, y + 2), new Point(x + 4, y + 6) }
                : new[] { new Point(x, y + 6), new Point(x + 8, y + 6), new Point(x + 4, y + 2) };
        }

        private void btnSubSave_Click(object sender, EventArgs e)
        {
            lock (plug.Config)
            {
                // A copy, so that later edits still only apply when saved or accepted with OK.
                plug.Config.Substitutions = CopySubstitutions(subs);
            }
            // Same as the save button of the main window, including its warning after a failed load.
            plug.ui.saveConfigurationManuallyToolStripMenuItem_Click(this, e);
            btnSubSave.Enabled = false;
        }

        private string Capitalize(string str)
        {
            if (str == null)
            {
                return null;
            }
            if (str.Length > 1)
            {
                return char.ToUpper(str[0]) + str.Substring(1);
            }
            return str.ToUpper();
        }

        private void btnSubAdd_Click(object sender, EventArgs e)
        {
            using (Forms.SubstitutionForm sf = new Forms.SubstitutionForm())
            {
                sf.SettingsFromSubstitution(null);
                sf.Text = I18n.Translate("internal/UserInterface/addsubstitution", "Add new substitution");
                sf.btnOk.Text = I18n.Translate("internal/UserInterface/add", "Add");
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    Configuration.Substitution sub = new Configuration.Substitution();
                    sf.SettingsToSubstitution(sub);
                    subs.Add(sub);
                    subs.Sort();
                    btnSubSave.Enabled = true;
                    RefreshSubstitutionView(sub);
                }
            }
        }

        private void btnSubEdit_Click(object sender, EventArgs e)
        {
            using (Forms.SubstitutionForm sf = new Forms.SubstitutionForm())
            {
                DataGridViewRow r = dgvSubstitutions.SelectedRows[0];
                Configuration.Substitution sub = subsView[r.Index];
                sf.SettingsFromSubstitution(sub);
                sf.Text = I18n.Translate("internal/UserInterface/editsubstitution", "Edit substitution '{0}'", sub.SearchFor);
                sf.btnOk.Text = I18n.Translate("internal/UserInterface/savechanges", "Save changes");
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    sf.SettingsToSubstitution(sub);
                    subs.Sort();
                    btnSubSave.Enabled = true;
                    RefreshSubstitutionView(sub);
                }
            }
        }

        private void btnSubRemove_Click(object sender, EventArgs e)
        {
            string temp;
            if (dgvSubstitutions.SelectedRows.Count > 1)
            {
                temp = I18n.Translate("internal/ConfigurationForm/areyousurepluralsub", "Are you sure you want to remove the selected substitutions?");
            }
            else
            {
                temp = I18n.Translate("internal/ConfigurationForm/areyousuresingularsub", "Are you sure you want to remove the selected substitution?");
            }
            switch (MessageBox.Show(this, temp, I18n.Translate("internal/ConfigurationForm/confirmremoval", "Confirm removal"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                case DialogResult.Yes:
                    List<Configuration.Substitution> toRem = new List<Configuration.Substitution>();
                    foreach (DataGridViewRow r in dgvSubstitutions.SelectedRows)
                    {
                        toRem.Add(subsView[r.Index]);
                    }
                    foreach (Configuration.Substitution sub in toRem)
                    {
                        subs.Remove(sub);
                    }
                    btnSubSave.Enabled = true;
                    RefreshSubstitutionView();
                    break;
            }
        }

        private void dgvSubstitutions_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Space)
            {
                ToggleSubstitutions(dgvSubstitutions.SelectedRows.Cast<DataGridViewRow>().Select(r => r.Index));
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Delete)
            {
                if (btnSubRemove.Enabled == true)
                {
                    btnSubRemove_Click(this, null);
                }
            }
        }

        private void dgvSubstitutions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colSubEnabled.Index || e.ColumnIndex == colSubRegex.Index)
            {
                // The second click of a fast double click only arrives here.
                dgvSubstitutions_CellClick(sender, e);
                return;
            }
            if (e.RowIndex < 0) return;
            dgvSubstitutions.ClearSelection();
            dgvSubstitutions.Rows[e.RowIndex].Selected = true;
            btnSubEdit_Click(sender, null);
        }

        #endregion

        #region Updates

        private void btnUpdateCheck_Click(object sender, EventArgs e)
        {
            plug.UpdateLastChecked = DateTime.Now;
            switch (cbxUpdateMethod.SelectedIndex)
            {
                case 0:
                    plug.CheckForUpdatesBuiltin(alwaysNotify: true); 
                    break;
                case 1:
                    plug.CheckForUpdatesACT();
                    break;
                case 2:
                    plug.CheckForUpdatesExternal(txtUpdateChannelUrl.Text, notifyIfLatest: true);
                    break;
            }
        }

        private void cbxUpdateChannel_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblUpdateChannelUrl.Enabled = (cbxUpdateMethod.SelectedIndex == 2);
            lblExternalUpdateWarn.Visible = lblUpdateChannelUrl.Enabled;
            txtUpdateChannelUrl.Enabled = lblUpdateChannelUrl.Enabled;
        }

        #endregion

        #region Security

        private void SecuritySettingsFromConfiguration(Configuration cfg)
        {
            IEnumerable<Configuration.APIUsage> apis = cfg.GetAPIUsages() ?? plug.GetDefaultAPIUsages();
            foreach (Configuration.APIUsage ap in apis)
            {
                dgvApiAccess.Rows.Add(new object[] { ap.Name, ap.AllowLocal, ap.AllowRemote, ap.AllowAdmin });
            }
            Configuration.ScriptUsageEnum us = cfg.UnsafeUsage;
            dgvAdditionalFeatures.Rows.Add(new object[] {
                "Unsafe",
                us.HasFlag(Configuration.ScriptUsageEnum.AllowLocal),
                us.HasFlag(Configuration.ScriptUsageEnum.AllowRemote),
                us.HasFlag(Configuration.ScriptUsageEnum.AllowAdmin)
            });
            us = cfg.DynamicUsage;
            dgvAdditionalFeatures.Rows.Add(new object[] {
                "Dynamic",
                us.HasFlag(Configuration.ScriptUsageEnum.AllowLocal),
                us.HasFlag(Configuration.ScriptUsageEnum.AllowRemote),
                us.HasFlag(Configuration.ScriptUsageEnum.AllowAdmin)
            });
        }

        private void SecuritySettingsToConfiguration(Configuration cfg)
        {
            // APIs
            MethodInfo setter = cfg.GetType().GetMethod("AddAPIUsage", BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (DataGridViewRow r in dgvApiAccess.Rows)
            {
                Configuration.APIUsage au = new Configuration.APIUsage()
                {
                    Name = (string)r.Cells[0].Value,
                    AllowLocal = (bool)r.Cells[1].Value,
                    AllowRemote = (bool)r.Cells[2].Value,
                    AllowAdmin = (bool)r.Cells[3].Value
                };
                setter.Invoke(cfg, new object[] { au, true });
            }

            // Additional features
            foreach (DataGridViewRow r in dgvAdditionalFeatures.Rows)
            {
                string Name = (string)r.Cells[0].Value;
                bool AllowLocal = (bool)r.Cells[1].Value;
                bool AllowRemote = (bool)r.Cells[2].Value;
                bool AllowAdmin = (bool)r.Cells[3].Value;
                
                MethodInfo featureSetter = null;
                switch (Name.ToLower())
                {
                    case "unsafe":
                        {
                            featureSetter = cfg.GetType().GetMethod("SetUnsafeUsage", BindingFlags.NonPublic | BindingFlags.Instance);
                            break;
                        }
                    case "dynamic":
                        {
                            featureSetter = cfg.GetType().GetMethod("SetDynamicUsage", BindingFlags.NonPublic | BindingFlags.Instance);
                            break;
                        }
                }
                Configuration.ScriptUsageEnum us = Configuration.ScriptUsageEnum.None;
                if (AllowLocal == true) us |= Configuration.ScriptUsageEnum.AllowLocal;
                if (AllowRemote == true) us |= Configuration.ScriptUsageEnum.AllowRemote;
                if (AllowAdmin == true) us |= Configuration.ScriptUsageEnum.AllowAdmin;
                featureSetter.Invoke(cfg, new object[] { us });
            }
        }

        private void btnUnlockSecurity_Click(object sender, EventArgs e)
        {
            string temp = I18n.Translate("internal/ConfigurationForm/securityunlockwarning", "Altering any of the security settings below may expose your system to outsiders, and in the worst case, malicious users may be able to render your system inoperable or gain access to your personal information. Are you sure you understand the risks involved and know what you are doing, and still wish to continue altering these settings?");
            switch (MessageBox.Show(this, temp, I18n.Translate("internal/ConfigurationForm/confirmsecurityunlock", "Confirm unlock"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                case DialogResult.Yes:
                    dgvApiAccess.Enabled = true;
                    dgvApiAccess.ReadOnly = false;
                    dgvAdditionalFeatures.Enabled = true;
                    dgvAdditionalFeatures.ReadOnly = false;
                    btnUnlockSecurity.Visible = false;                    
                    break;
            }
        }

        private void dgvApiAccess_SelectionChanged(object sender, EventArgs e)
        {
            dgvApiAccess.ClearSelection();
        }

        private void dgvApiAccess_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex <= 0)
            {
                return;
            }
            DataGridViewRow r = dgvApiAccess.Rows[e.RowIndex];
            DataGridViewCell c = r.Cells[e.ColumnIndex];
            if (c.Value is bool value)
            {
                c.Value = !value;
            }
        }

        private void dgvApiAccess_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvApiAccess_CellContentClick(sender, e);
        }

        private void dgvAdditionalFeatures_SelectionChanged(object sender, EventArgs e)
        {
            dgvAdditionalFeatures.ClearSelection();
        }

        private void dgvAdditionalFeatures_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex <= 0)
            {
                return;
            }
            DataGridViewRow r = dgvAdditionalFeatures.Rows[e.RowIndex];
            DataGridViewCell c = r.Cells[e.ColumnIndex];
            if (c.Value is bool value)
            {
                c.Value = !value;
            }
        }

        private void dgvAdditionalFeatures_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvAdditionalFeatures_CellContentClick(sender, e);
        }

        #endregion

        #region Miscellaneous

        private void cbxAutosaveConfig_CheckedChanged(object sender, EventArgs e)
        {
            lblAutosaveInterval.Enabled = cbxAutosaveConfig.Checked;
            nudAutosaveMinutes.Enabled = cbxAutosaveConfig.Checked;
        }

        private void btnTriggerTemplate_Click(object sender, EventArgs e)
        {
            using (TriggerForm tf = new TriggerForm(template, plug.ui.treeView, plug.ui.imlTriggerTree))
            {
                Trigger.TriggerSourceEnum oldSource = template.Source;
                tf.Text = I18n.Translate("internal/UserInterface/edittemplatetrigger", "Edit template trigger");
                if (tf.ShowDialog() == DialogResult.OK)
                {
                    lock (template) // verified
                    {
                        tf.SettingsToTrigger(template);
                    }
                }
            }
        }

        #endregion

    }

}
