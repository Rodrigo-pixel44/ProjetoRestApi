using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace ProjetoRestApi.Views
{
    internal class PostViewModel : ObservableObject
    {
        [ObservableProperty]
        private int userId;

        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string body;

        [ObservableProperty]
        private string title;

        public ICommand BuscarPostagensCommand { get;}

       public PostViewModel()
        {
            BuscarPostagensCommand = new Command(BuscarPostagens);

        }

        //getPosts

        public void BuscarPostagens()
        {

            //GetDado();

            UserId = 0;
            Id = 0;
            Body = string.Empty;
            Title = string.Empty;

        }




    }
}
