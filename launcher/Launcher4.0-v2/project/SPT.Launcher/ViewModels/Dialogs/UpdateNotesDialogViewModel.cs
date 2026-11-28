using System.Collections.Generic;
using System.Collections.ObjectModel;
using SPT.Launcher.Base.Helpers;
using SPT.Launcher.Controllers;
using SPT.Launcher.Helpers;
using ReactiveUI;

namespace SPT.Launcher.ViewModels.Dialogs
{
    /// <summary>
    /// Item 035: ViewModel do modal de notas de atualizações do servidor/launcher.
    /// Exibe as notas em ordem decrescente, formatando títulos, tópicos, adições e remoções.
    /// </summary>
    public class UpdateNotesDialogViewModel : ViewModelBase
    {
        public string Title => LocalizationProvider.Instance.update_notes_dialog_title;
        public string CloseButtonText => LocalizationProvider.Instance.update_notes_close_button;
        public string EmptyText => LocalizationProvider.Instance.no_updates_available;

        private ObservableCollection<UpdateReleaseGroup> _releases = new();
        public ObservableCollection<UpdateReleaseGroup> Releases
        {
            get => _releases;
            set => this.RaiseAndSetIfChanged(ref _releases, value);
        }

        public bool HasUpdates => Releases != null && Releases.Count > 0;

        public UpdateNotesDialogViewModel(IEnumerable<ServerManager.TrlUpdateReleaseDto> updates = null) : base(null)
        {
            if (updates != null)
            {
                var parsedList = UpdateNotesParser.ParseReleases(updates);
                Releases = new ObservableCollection<UpdateReleaseGroup>(parsedList);
            }
            this.RaisePropertyChanged(nameof(HasUpdates));
        }
    }
}
