using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using backend.Models;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private static readonly List<Movie> Movies = new()
        {
            new Movie {
                Id = "1",
                Title = "Inception",
                Description = "Sci-fi thriller",
                PosterUrl = "/posters/inception.jpg",
                Category = "Movies",
                Genre = "Science Fiction",
                ReleaseYear = 2010,
                Rating = 8.8
            },
            new Movie {
                Id = "2",
                Title = "Interstellar",
                Description = "Space epic",
                PosterUrl = "/posters/interstellar.jpg",
                Category = "Movies",
                Genre = "Science Fiction",
                ReleaseYear = 2014,
                Rating = 8.6
            },
            new Movie {
                Id = "3",
                Title = "Crash Landing on You",
                Description = "Romantic K-Drama",
                PosterUrl = "/posters/crashlandingonyou.jpg",
                Category = "K-Drama",
                Genre = "Romance / Drama",
                ReleaseYear = 2019,
                Rating = 8.7
            },
            new Movie {
                Id = "4",
                Title = "Naruto",
                Description = "Anime adventure",
                PosterUrl = "/posters/naruto.jpg",
                Category = "Anime",
                Genre = "Action / Adventure",
                ReleaseYear = 2002,
                Rating = 8.3
            },
            new Movie {
                Id = "5",
                Title = "Breaking Bad",
                Description = "A chemistry teacher turned meth kingpin",
                PosterUrl = "/posters/breakingbad.jpg",
                Category = "TV Series",
                Genre = "Crime / Drama",
                ReleaseYear = 2008,
                Rating = 9.5
            },
            new Movie {
                Id = "6",
                Title = "Havoc",
                Description = "A gritty crime drama starring Tom Hardy, directed by Gareth Evans.",
                PosterUrl = "/posters/havoc.jpg",
                Category = "Movies",
                Genre = "Action Thriller",
                ReleaseYear = 2005,
                Rating = 5.6
            },
            new Movie {
                Id = "7",
                Title = "One Battle After Another",
                Description = "A powerful story of survival and sacrifice, now trending on streaming.",
                PosterUrl = "/posters/onebattleafteranother.jpg",
                Category = "Movies",
                Genre = "War Drama",
                ReleaseYear = 2025,
                Rating = 8.0
            },
            new Movie {
                Id = "8",
                Title = "In a Violaent Nature",
                Description = "It is crucial to find ways to minimize the violent nature of negotiations with suppliers.",
                PosterUrl = "/posters/inaviolentnature.jpg",
                Category = "Movies",
                Genre = "Slasher, Folk, Horror,Thriller",
                ReleaseYear = 2024,
                Rating = 5.5
            },
             new Movie {
                Id = "9",
                Title = "Wicked: For Good",
                Description = "I may have been wicked, but I'm choosing good for the rest of my life.",
                PosterUrl = "/posters/wickedforgood.jpg",
                Category = "Movies",
                Genre = "Fantasy, Musical, Romance",
                ReleaseYear = 2025,
                Rating = 7.1
            },
            new Movie {
                Id = "10",
                Title = "F1",
                Description = "I may have left the track behind, but I'm racing again to prove myself for the rest of my life.",
                PosterUrl = "/posters/f1.jpg",
                Category = "Movies",
                Genre = "Action, Drama, Sport",
                ReleaseYear = 2025,
                Rating = 9.5
            },
             new Movie {
                Id = "11",
                Title = "Gladiator II",
                Description = "I once walked away from the arena, but now I rise again, ready to fight for the life and legacy I refuse to lose.",
                PosterUrl = "/posters/gladiator2.jpg",
                Category = "Movies",
                Genre = "Action, Historical Drama",
                ReleaseYear = 2024,
                Rating = 7.2
            },
             new Movie {
                Id = "12",
                Title = "Deadpool and Wolverine",
                Description = "I’ve broken too many rules already, but this time I’m teaming up to save a world that barely deserves us.",
                PosterUrl = "/posters/deadpoolandwolverine.jpg",
                Category = "Movies",
                Genre = "Action, Comedy, Superhero",
                ReleaseYear = 2024,
                Rating = 8.0
            },
              new Movie {
                Id = "13",
                Title = "The Night Agent",
                Description = "I’ve trained for shadows, but tonight the stakes force me into the light.",
                PosterUrl = "/posters/thenightagent.jpg",
                Category = "Tv Series",
                Genre = "Action Thriller",
                ReleaseYear = 2023,
                Rating = 9.2
            },
             new Movie {
                Id = "14",
                Title = "Tulsa King",
                Description = "I was sent away from the life I knew, but now I’m back to reclaim power and make my own rules.",
                PosterUrl = "/posters/tulsaking.jpg",
                Category = "Tv Series",
                Genre = "Crime, Drama",
                ReleaseYear = 2022,
                Rating = 7.9
            },
             new Movie {
                Id = "15",
                Title = "Stranger Things",
                Description = "A small town hides big secrets, and only a few brave souls can uncover the truth before it’s too late.",
                PosterUrl = "/posters/strangerthings.jpg",
                Category = "Tv Series",
                Genre = "Drama, Mystery, Sci-fi, Fantasy",
                ReleaseYear = 2016,
                Rating = 10.0
            },
             new Movie {
                Id = "16",
                Title = "The Rainmaker",
                Description = "A relentless lawyer takes on the powerful and corrupt, determined to bring justice no matter the cost.",
                PosterUrl = "/posters/therainmaker.jpg",
                Category = "Tv Series",
                Genre = "Drama, Mystery",
                ReleaseYear = 2025,
                Rating = 9.5
            },
             new Movie {
                Id = "17",
                Title = "Scorpion",
                Description = "A team of geniuses must outsmart impossible odds to stop threats that could destroy the world.",
                PosterUrl = "/posters/scorpion.jpg",
                Category = "Tv Series",
                Genre = "Action, Adventure, Drama",
                ReleaseYear = 2014,
                Rating = 9.5
            },
             new Movie {
                Id = "18",
                Title = "Pluribus",
                Description = "While the world merges into one utopian hive-mind, one lone woman fights to keep her humanity and decide what true freedom really means.",
                PosterUrl = "/posters/pluribus.jpg",
                Category = "Tv Series",
                Genre = "Crime, Drama",
                ReleaseYear = 2025,
                Rating = 8.0
            },
             new Movie {
                Id = "19",
                Title = "The Last Samurai Standing",
                Description = "A soldier from a distant land must embrace a foreign code of honor to protect a culture on the brink of destruction.",
                PosterUrl = "/posters/lastsamuraistanding.jpg",
                Category = "Tv Series",
                Genre = "Historical, Action",
                ReleaseYear = 2025,
                Rating = 7.8
            },
             new Movie {
                Id = "20",
                Title = "All’s Fair",
                Description = "A team of fierce women lawyers walks away from the old firm — and fights to flip divorce from ruin into power, one case at a time.",
                PosterUrl = "/posters/allsfair.jpg",
                Category = "Tv Series",
                Genre = "Dark Comedy, Legal Drama",
                ReleaseYear = 2025,
                Rating = 7.5
            },
             new Movie {
                Id = "21",
                Title = "The Pitt",
                Description = "For one brutal 15‑hour shift, a team of doctors races against time — fighting to save lives when every second can mean the difference between hope and heartbreak.",
                PosterUrl = "/posters/thepitt.jpg",
                Category = "Tv Series",
                Genre = "Medical Drama",
                ReleaseYear = 2025,
                Rating = 7.9
            },
             new Movie {
                Id = "22",
                Title = "It: Welcome to Derry",
                Description = "When children start vanishing in a quiet town, a handful of outsiders must face the darkness beneath Derry before its fear devours them all.",
                PosterUrl = "/posters/welcometoderry.jpg",
                Category = "Tv Series",
                Genre = "Horror, Supernatural, Thriller",
                ReleaseYear = 2025,
                Rating = 7.9
            },
             new Movie {
                Id = "23",
                Title = "Reacher",
                Description = "A lone drifter with unmatched skills uncovers a deadly conspiracy and must bring justice on his own terms.",
                PosterUrl = "/posters/reacher.jpg",
                Category = "Tv Series",
                Genre = "Action, Crime, Mystery",
                ReleaseYear = 2022,
                Rating = 9.5
            },
             new Movie {
                Id = "24",
                Title = "Kaiju No.8",
                Description = "A man caught between ordinary life and monstrous battles must fight to protect humanity while confronting the power within himself.",
                PosterUrl = "/posters/kaiju.jpg",
                Category = "Anime",
                Genre = "Action, Sci-Fi",
                ReleaseYear = 2024,
                Rating = 7.7
            },
             new Movie {
                Id = "25",
                Title = "DAN DA DAN",
                Description = "Two unlikely allies dive into the supernatural, facing spirits and curses with courage, chaos, and a touch of humor.",
                PosterUrl = "/posters/dandadan.jpg",
                Category = "Anime",
                Genre = "Supernatural, Comedy",
                ReleaseYear = 2025,
                Rating = 8.2
            },
             new Movie {
                Id = "26",
                Title = "SPY x FAMILY",
                Description = "A master spy, a skilled assassin, and a psychic child must keep their secrets hidden while pretending to be the perfect family.",
                PosterUrl = "/posters/spyxfamily.jpg",
                Category = "Anime",
                Genre = "Action, Comedy, Slice of Life",
                ReleaseYear = 2022,
                Rating = 8.5
            }, 
             new Movie {
                Id = "27",
                Title = "Dr. STONE",
                Description = "After humanity is mysteriously petrified, a brilliant young scientist must rebuild civilization from scratch using the power of science.",
                PosterUrl = "/posters/drstone.jpg",
                Category = "Anime",
                Genre = "Sci-Fi, Adventure",
                ReleaseYear = 2019,
                Rating = 8.2
            }, 
             new Movie {
                Id = "28",
                Title = "My Dress-Up Darling",
                Description = "A shy craftsman and a lively girl bond over cosplay, discovering friendship, creativity, and courage to be themselves.",
                PosterUrl = "/posters/mydressupdarling.jpg",
                Category = "Anime",
                Genre = "Romance, Slice of Life",
                ReleaseYear = 2022,
                Rating = 8.1
            }, 
             new Movie {
                Id = "29",
                Title = "SAKAMOTO DAYS",
                Description = "A legendary hitman tries to live a peaceful life as a shopkeeper, but old enemies and unexpected chaos keep pulling him back into the action.",
                PosterUrl = "/posters/sakamotodays.jpg",
                Category = "Anime",
                Genre = "Action, Comedy",
                ReleaseYear = 2021,
                Rating = 8.5
            },
             new Movie {
                Id = "30",
                Title = "My Mister",
                Description = "A middle-aged man burdened by life’s hardships crosses paths with a young woman struggling with her own pain, and together they form an unexpected bond that teaches them resilience, healing, and the quiet strength of human connection.",
                PosterUrl = "/posters/mymister.jpg",
                Category = "K-Drama",
                Genre = "Slice of Life, Drama",
                ReleaseYear = 2018,
                Rating = 9.1
            },  
             new Movie {
                Id = "31",
                Title = "Twenty-Five Twenty-One",
                Description = "Amidst the challenges of youth and the turbulence of dreams deferred, two young hearts navigate love, ambition, and the bittersweet moments that shape who they become.",
                PosterUrl = "/posters/twentyfivetwentyone.jpg",
                Category = "K-Drama",
                Genre = "Romance, Coming-of-Age",
                ReleaseYear = 2022,
                Rating = 8.6
            },
            new Movie {
                Id = "32",
                Title = "The Glory",
                Description = "A woman meticulously plots revenge against those who tormented her in high school, using patience, strategy, and determination to make them pay for the pain they caused.",
                PosterUrl = "/posters/theglory.jpg",
                Category = "K-Drama",
                Genre = "Revenge Thriller",
                ReleaseYear = 2022,
                Rating = 8.1
            }, 
              new Movie {
                Id = "33",
                Title = "Extraordinary Attorney Woo",
                Description = "A brilliant young lawyer with autism navigates the challenges of the courtroom and society, proving her talent and resilience while forming meaningful connections along the way.",
                PosterUrl = "/posters/extraordinaryattorneywoo.jpg",
                Category = "K-Drama",
                Genre = "Legal, Drama, Comedy",
                ReleaseYear = 2022,
                Rating = 8.7
            }, 
             new Movie {
                Id = "34",
                Title = "Bloodhounds",
                Description = "Two determined debt collectors take on dangerous criminals in Seoul, navigating a world of violence and betrayal while relying on skill, wits, and each other to survive.",
                PosterUrl = "/posters/bloodhounds.jpg",
                Category = "K-Drama",
                Genre = "Action, Crime",
                ReleaseYear = 2023,
                Rating = 8.0
            },
             new Movie {
                Id = "35",
                Title = "Death Note",
                Description = "A brilliant high school student discovers a mysterious notebook that can kill anyone whose name is written in it, setting off a high-stakes battle of wits with a genius detective as morality, power, and justice collide.",
                PosterUrl = "/posters/deathnote.jpg",
                Category = "Anime",
                Genre = "Mystery, Thriller, Supernatural",
                ReleaseYear = 2006,
                Rating = 8.6
            }, 
            new Movie {
                Id = "36",
                Title = "One Punch Man",
                Description = "A hero so powerful he can defeat any enemy with a single punch struggles with boredom and the search for meaning, as he faces increasingly bizarre villains and discovers what it truly means to be a hero.",
                PosterUrl = "/posters/onepunchman.jpg",
                Category = "Anime",
                Genre = "Action, Comedy, Superhero",
                ReleaseYear = 2015,
                Rating = 8.4
            },
            new Movie {
                Id = "37",
                Title = "Bleach",
                Description = "A teenager gains the powers of a Soul Reaper and must protect the living world from malevolent spirits, facing dangerous enemies, uncovering hidden truths, and growing into his role as a guardian of the afterlife.",
                PosterUrl = "/posters/bleach.jpg",
                Category = "Anime",
                Genre = "Action, Supernatural, Shonen",
                ReleaseYear = 2004,
                Rating = 8.1
            },
             new Movie {
                Id = "38",
                Title = "One Piece",
                Description = "A young pirate with dreams of finding the legendary treasure sets sail with a loyal crew, facing formidable foes, uncovering mysteries of the world, and chasing adventure, friendship, and freedom across the seas.",
                PosterUrl = "/posters/onepiece.jpg",
                Category = "Anime",
                Genre = "Adventure, Comedy, Fantasy",
                ReleaseYear = 1999,
                Rating = 8.9
            },
             new Movie {
                Id = "39",
                Title = "Sword Art Online",
                Description = "Players trapped in a virtual reality game must fight to survive, and a skilled gamer forms bonds, faces life-or-death challenges, and discovers the power of love and courage in a digital world.",
                PosterUrl = "/posters/swordartonline.jpg",
                Category = "Anime",
                Genre = "Sci-Fi, Adventure, Romance",
                ReleaseYear = 2012,
                Rating = 7.6
            }, 
             new Movie {
                Id = "40",
                Title = "Demon Slayer (Kimetsu no Yaiba)",
                Description = "In a world where demons walk among us, a group of hunters must confront dark forces and unravel deadly secrets — risking everything to protect innocent lives from evil that thrives in the shadows.",
                PosterUrl = "/posters/demonslayer.jpg",
                Category = "Anime",
                Genre = "Action, Fantasy, Adventure",
                ReleaseYear = 2019,
                Rating = 8.6
            }, 
             new Movie {
                Id = "41",
                Title = "Dragon Ball Z",
                Description = "Heroes with incredible powers defend Earth from powerful enemies, facing epic battles, personal growth, and the limits of their strength while protecting friends, family, and the universe from destruction.",
                PosterUrl = "/posters/dragonballz.jpg",
                Category = "Anime",
                Genre = "Action, Martial Arts, Adventure",
                ReleaseYear = 1989,
                Rating = 8.7
            },
            new Movie {
                Id = "42",
                Title = "Fullmetal Alchemist: Brotherhood",
                Description = "Two brothers use alchemy to try to undo a tragic mistake, embarking on a dangerous journey filled with dark secrets, powerful enemies, and the quest to restore what they’ve lost while discovering the true meaning of sacrifice and brotherhood.",
                PosterUrl = "/posters/fullmetal.jpg",
                Category = "Anime",
                Genre = "Adventure, Fantasy, Drama",
                ReleaseYear = 2009,
                Rating = 9.1
            },

        };    

        // GET /api/movies
        [HttpGet]
        public ActionResult<IEnumerable<Movie>> Get() => Ok(Movies);

        // GET /api/movies/1
        [HttpGet("{id}")]
        public ActionResult<Movie> GetById(string id)
        {
            var movie = Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        // GET /api/movies/category/Anime
        [HttpGet("category/{category}")]
        public ActionResult<IEnumerable<Movie>> GetByCategory(string category)
        {
            var filtered = Movies
                .Where(m => m.Category.Equals(category, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(filtered);
        }

        // POST /api/movies
        [HttpPost]
        public ActionResult<Movie> AddMovie([FromBody] Movie newMovie)
        {
            newMovie.Id = (Movies.Count + 1).ToString();
            Movies.Add(newMovie);
            return CreatedAtAction(nameof(GetById), new { id = newMovie.Id }, newMovie);
        }
    }
}