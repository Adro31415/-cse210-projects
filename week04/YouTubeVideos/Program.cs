using System;

class Program
{
    static void Main(string[] args)
    {
    
        //create videos
        Video video1 = new Video("How to Build a Mechanical Keyboard from Scratch", "Keycap Studio", 845);
        Video video2 = new Video("15-Minute Garlic Butter Pasta for Busy Weeknights", "Everyday Skillet", 412);
        Video video3 = new Video("Why Deep-Sea Submersibles Use Titanium Spheres", "Ocean Engineering Explained", 1130);
        Video video4 = new Video("Beginner's Guide to Astrophotography with a Standard Tripod", "Night Sky Lab", 690);
       
        //add comments to each video
        //comments for video1
        video1.SetAddToListOfComments(new Comment("Marcus Vance", "The sound test at the end sold me on those tactile switches."));
        video1.SetAddToListOfComments(new Comment("Elena Rostova", "Thanks for explaining how to lube the stabilizers without overdoing it."));
        video1.SetAddToListOfComments(new Comment("Devon Brooks", "Been putting off my first custom build for months, finally ordering parts tonight."));
        video1.SetAddToListOfComments(new Comment("Sora Takahashi", "What keycap profile are you using on the spacebar?"));
        //comments for video2
        video2.SetAddToListOfComments(new Comment("Priya Nair", "Made this after work today and didn't even need a side dish."));
        video2.SetAddToListOfComments(new Comment("Liam O'Connor", "Saving the pasta water really makes the sauce emulsify properly."));
        video2.SetAddToListOfComments(new Comment("Hannah Kim", "Added some roasted cherry tomatoes and red pepper flakes, turned out great."));
        //comments for video3
        video3.SetAddToListOfComments(new Comment("Carlos Mendez", "That pressure comparison at 4,000 meters puts everything into perspective."));
        video3.SetAddToListOfComments(new Comment("Tessa Lindqvist", "Always wondered why acrylic viewports are shaped like truncated cones."));
        video3.SetAddToListOfComments(new Comment("Jordan Patel", "Best breakdown of hydrostatic pressure I have seen on this platform."));
        video3.SetAddToListOfComments(new Comment("Noah Lind", "Please do a follow-up episode on robotic manipulator arms."));
        //comments for video4
        video4.SetAddToListOfComments(new Comment("Aisha Al-Mansoor", "The 500 rule tip immediately stopped my stars from trailing."));
        video4.SetAddToListOfComments(new Comment("Grant Miller", "Tried this in my backyard with a kit lens and actually caught the Orion Nebula."));
        video4.SetAddToListOfComments(new Comment("Chloe Bennett", "Could you cover free stacking software in your next tutorial?"));

        //put the videos on a list
        List<Video> videos = new List<Video>()
        {
            video1,
            video2,
            video3,
            video4
        };

        foreach(Video a in videos)
        {
            Console.WriteLine("");
            Console.WriteLine($"Title: {a.GetTitle()} - Author: {a.GetAuthor()} - Length: {a.GetLength()} - Number of comments: {a.NumberOfComments()}");
            Console.WriteLine("Comments: ");
            a.GetComments();
        }
    }
}