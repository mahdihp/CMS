using Data.Context;
using Data.Entities;
using Data.Repositories;

namespace CMS_UI
{
    public partial class Form1 : Form
    {
        private readonly IUserRepository _repository;

        public Form1(IUserRepository repository)
        {
            InitializeComponent();

            _repository = repository;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            var user = new User { 
             Age = 37,
             FullName = "ali"
            
            };
            await _repository.AddAsync(user);

            var all = await _repository.GetAllAsync();
            MessageBox.Show(all.Count + "");
        }
    }
}
