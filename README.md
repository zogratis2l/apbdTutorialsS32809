"# apbdTutorialsS32809" 
Add information.
This merge was not a fast-forward because both branches had new commits.
After creating the branch feature-max and adding the CalculateMax method, an independent commit was made on the main branch by updating the README file. 
Because both branches had different histories, Git created a merge commit instead of simply moving the main pointer forward.

Add information2

1.Git performs a fast-forward merge when the target branch has no new commits after the feature branch was created. In this case, Git simply moves the branch pointer forward without 
creating a new commit.
A merge commit is created when both branches have new commits.

2.Merge combines two branches and preserves the branching history by creating a merge commit. Rebase rewrites the commit history by moving commits from one branch on top of another.

3.A conflict occurred because the same part of the code was modified in both the main branch and the feature-conflict branch. The conflict was resolved by reviewing both changes and combining 
them into a single correct implementation.