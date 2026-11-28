using System;
using System.Collections.Generic;
using System.Text;

namespace ProjetoRestApi.Service
{
    public class PostService
    {

        private HttpClient httpclient;
        Post post = new Post();
        public Post getPost()
        {
            Uri uri = new Uri("https://jsonplaceholder.typicode.com/posts");

            HttpResponseMessage response = 

            return post();

        }

    }
}
