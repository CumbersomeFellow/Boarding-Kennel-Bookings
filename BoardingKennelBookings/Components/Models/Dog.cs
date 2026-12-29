namespace BoardingKennelBookings.Components.Models
{
    public class Dog
    {
        public string DogName { get; set; }
        public Guid ID { get; set; }

        public string Breed { get; set; }

        public string? VacinationCertificateImage { get; set; }

        public string? MedicalNotes { get; set; }

        public string? Food {  get; set; }

        public string? Notes { get; set; }

        public int? Age { get; set; }

        public bool IsNeutered { get; set; }

        public Guid OwnerID { get; set; }

        public Owner Owner { get; set; }


        public Dog( string DogName, string Breed, Guid OwnerID, string VacinationCertificateImage, string? MedicalNotes,  string? Notes, int? Age, bool IsNeutered, string Food) {
            this.ID = Guid.NewGuid();
            this.DogName = DogName;
            this.Breed = Breed;
            this.OwnerID = OwnerID;
            this.VacinationCertificateImage = VacinationCertificateImage;
            this.MedicalNotes = MedicalNotes;
            this.Notes = Notes;
            this.Age = Age;
            this.IsNeutered = IsNeutered;
            this.Food = Food;
        }   

        public Dog() { }
    }
}
