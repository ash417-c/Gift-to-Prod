using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

public class DatabaseService
{
    private readonly string _connectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=NotesDb;Trusted_Connection=True;";

    public void TestConnection()
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
        }
    }
}

namespace Gift_to_Prod.ViewModel
{
    public class Note
    {
        public string Id { get; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public string Body { get; set; }

        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        public bool IsSynced { get; set; } = false;
    }
    internal class NotesViewModel
    {
        public ObservableCollection<Note> Notes { get; set; } = new();
        public ObservableCollection<Note> FilteredNotes { get; set; } = new();

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterNotes();
            }
        }

        public ICommand AddNoteCommand { get; }
        public ICommand RemoveNoteCommand { get; }

        public NotesViewModel()
        {
            AddNoteCommand = new Command(AddNote);
            RemoveNoteCommand = new Command<Note>(RemoveNote);
        }

        private void AddNote()
        {
            var note = new Note { Title = "New Note", Body = "Body text..." };
            Notes.Add(note);
            FilterNotes();
        }

        private void RemoveNote(Note note)
        {
            if (note == null) return;
            Notes.Remove(note);
            FilterNotes();
        }

        private void FilterNotes()
        {
            FilteredNotes.Clear();

            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? Notes
                : new ObservableCollection<Note>(
                    Notes.Where(n =>
                        n.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        n.Body.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

            foreach (var note in filtered)
                FilteredNotes.Add(note);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
