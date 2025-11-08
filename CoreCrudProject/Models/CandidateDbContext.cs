using Microsoft.Data.SqlClient;
using System.Data;

namespace CoreCrudProject.Models
{
    public class CandidateDbContext
    {
        private readonly string _connectionString;

        public CandidateDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MyCon");
        }

        public void AddCandidate(CandidateDbModel candidateDb)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("sp_InsertCandidate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FullName", candidateDb.FullName);
            cmd.Parameters.AddWithValue("@Email", candidateDb.Email);
            cmd.Parameters.AddWithValue("@ContactNumber", candidateDb.ContactNumber);
            cmd.Parameters.AddWithValue("@Dob",candidateDb.Dob);
            cmd.Parameters.AddWithValue("@Gender",candidateDb.Gender);
            cmd.Parameters.AddWithValue("@Python", candidateDb.Python);
            cmd.Parameters.AddWithValue("@Java", candidateDb.Java);
            cmd.Parameters.AddWithValue("@CountryId", candidateDb.CountryId);
            cmd.Parameters.AddWithValue("@StateId", candidateDb.StateId);
            cmd.Parameters.AddWithValue("@CityId", candidateDb.CityId);
            cmd.Parameters.AddWithValue("@Photo", candidateDb.PhotoPath);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public CandidateDbModel GetCandidateById(int id)
        {
            CandidateDbModel candidateDb = new CandidateDbModel();
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("GetCandidateById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CandidateId", id);
            con.Open();
            SqlDataReader sdr= cmd.ExecuteReader();
            while (sdr.Read())
            {
                
                candidateDb.CandidateId = Convert.ToInt32(sdr["CandidateId"].ToString());
                candidateDb.FullName = sdr["FullName"].ToString();
                candidateDb.Email = sdr["Email"].ToString();
                candidateDb.ContactNumber = sdr["ContactNumber"].ToString();
                candidateDb.Dob = Convert.ToDateTime(sdr["Dob"].ToString());
                candidateDb.Gender = sdr["Gender"].ToString();
                candidateDb.Python = Convert.ToBoolean(sdr["Python"].ToString());
                candidateDb.Java = Convert.ToBoolean(sdr["Java"].ToString());
                candidateDb.CountryId = Convert.ToInt32(sdr["CountryId"].ToString());
                candidateDb.StateId = Convert.ToInt32(sdr["StateId"].ToString());
                candidateDb.CityId = Convert.ToInt32(sdr["CityId"].ToString());
                candidateDb.Countryname = sdr["CountryName"].ToString();
                candidateDb.Statename = sdr["StateName"].ToString();
                candidateDb.Cityname = sdr["CityName"].ToString();
                candidateDb.PhotoPath = Convert.ToString(sdr["Photo"].ToString());
                
            }
            return candidateDb;
        }
        public void UpdateCandidateData(CandidateDbModel candidateDb,int id)
        {
            SqlConnection con=new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("UpdateCandidate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CandidateId",id);
            cmd.Parameters.AddWithValue("@FullName", candidateDb.FullName);
            cmd.Parameters.AddWithValue("@Email", candidateDb.Email);
            cmd.Parameters.AddWithValue("@ContactNumber", candidateDb.ContactNumber);
            cmd.Parameters.AddWithValue("@Dob",candidateDb.Dob);
            cmd.Parameters.AddWithValue("@Gender", candidateDb.Gender);
            cmd.Parameters.AddWithValue("@Python", candidateDb.Python);
            cmd.Parameters.AddWithValue("@Java", candidateDb.Java);
            cmd.Parameters.AddWithValue("@CountryId", candidateDb.CountryId);
            cmd.Parameters.AddWithValue("@StateId", candidateDb.StateId);
            cmd.Parameters.AddWithValue("@CityId", candidateDb.CityId);
            cmd.Parameters.AddWithValue("@Photo", candidateDb.PhotoPath);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }

        public void DeleteData(int id)
        {
            SqlConnection con=new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("DeleteCandidateData", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CandidateId",id);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<CandidateDbModel> GetAllCandidates() 
        {
            List<CandidateDbModel> candidateDbModels=new List<CandidateDbModel>();
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("GetAllCandidate", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                CandidateDbModel candidateDb = new CandidateDbModel();
                candidateDb.CandidateId = Convert.ToInt32(sdr["CandidateId"].ToString());
                candidateDb.FullName = sdr["FullName"].ToString();
                candidateDb.Email = sdr["Email"].ToString();
                candidateDb.ContactNumber = sdr["ContactNumber"].ToString();
                candidateDb.Dob = Convert.ToDateTime(sdr["Dob"].ToString());
                candidateDb.Gender = sdr["Gender"].ToString();
                candidateDb.Python = Convert.ToBoolean(sdr["Python"].ToString());
                candidateDb.Java = Convert.ToBoolean(sdr["Java"].ToString());
                candidateDb.Countryname = sdr["CountryName"].ToString();
                candidateDb.Statename = sdr["StateName"].ToString();
                candidateDb.Cityname = sdr["CityName"].ToString();
                candidateDb.PhotoPath = sdr["Photo"].ToString();
                if (candidateDb.Python == true)
                {
                    candidateDb.Skills = "Python";
                }
                if (candidateDb.Java == true)
                {
                    if (!string.IsNullOrEmpty(candidateDb.Skills))
                    {
                        candidateDb.Skills += ", Java";
                    }
                    else
                    {
                        candidateDb.Skills = "Java";
                    }
                }
                candidateDbModels.Add(candidateDb);
            }
            return candidateDbModels;
        }
        public List<Country> GetCountryList()
        {
            List<Country> candidateDbs = new List<Country>();
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand cmd = new SqlCommand("GetCountry", con);
            cmd.CommandType = CommandType.StoredProcedure;
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while(sdr.Read())
            {
                Country candidateDb = new Country();
                candidateDb.CountryId = Convert.ToInt32(sdr["CountryId"].ToString());
                candidateDb.CountryName = sdr["CountryName"].ToString();
                candidateDbs.Add(candidateDb);
            }
            return candidateDbs;
        }

        public List<State> GetStateList(int countryID)
        {
          List<State> states = new List<State>();   
          SqlConnection con=new SqlConnection(_connectionString);
          SqlCommand cmd = new SqlCommand("GetState", con);
          cmd.CommandType = CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@CountryId",countryID);
          con.Open();
          SqlDataReader sdr = cmd.ExecuteReader();
          while (sdr.Read())
          {
           State state = new State();
           state.StateId = Convert.ToInt32(sdr["StateId"].ToString());
           state.StateName = sdr["StateName"].ToString();
           states.Add(state);
           }
           return states;
        }

        public List<City> GetCityList(int stateID)
        {
          List<City> cities = new List<City>();   
          SqlConnection con=new SqlConnection(_connectionString);
          SqlCommand cmd = new SqlCommand("GetCity", con);
          cmd.CommandType = CommandType.StoredProcedure;
          cmd.Parameters.AddWithValue("@StateId",stateID);
          con.Open();
          SqlDataReader sdr = cmd.ExecuteReader();
          while (sdr.Read())
          {
           City city = new City();
           city.CityId = Convert.ToInt32(sdr["CityId"].ToString());
           city.CityName = sdr["CityName"].ToString();
           cities.Add(city);
           }
           return cities;
        }
    }
}
