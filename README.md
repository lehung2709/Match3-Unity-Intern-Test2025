# Match3-Unity-Intern-Test2025
> This test project was developed using **Unity 6**. It took 4 hours to complete.

## **Task 1**
 Re-skinned all items into fish.

---

## **Task 2: Change Gameplay**

### Changes Implemented
1. Move items from the board to the **5 bottom cells** by tapping on them.  
2. Items cannot be moved back from the bottom cells to the board.  
3. When exactly **3 identical items** are in the bottom cells, they are cleared.  
4. **Win condition:** Clear all items from the board.  
5. **Lose condition:** All 5 bottom cells are filled.  
6. Added **Win** and **Lose** UI screens.  
7. Added **Home Screen** with:
   - **Autoplay (Win)**: The game plays automatically until it wins, with a 0.5s delay between actions.  
   - **Autoplay (Lose)**: The game plays automatically aiming to lose, with a 0.5s delay between actions.  

---

## **Task 3: Improve Gameplay**

### Improvements Made
1. Ensured the initial board contains all types of fish.  
2. Added animations:
   - When an item moves from the board to a bottom cell.  
   - When identical items are cleared (scaling to 0).  
3. Added **Time Attack Mode**:
   - **Time Attack** button on the Home Screen to start a separate game mode.  
   - In this mode:
     - The player no longer loses when all bottom cells are filled.  
     - The player can return an item from a bottom cell to its original position on the board by tapping it.  
     - The player loses if they fail to clear the board within **1 minute**.  
 ---
 ## Note
 - All scripts I added are inside the **GameRemake** folder.  
 - Start with the **Menu** scene.
 - Using **Unity 6** to develop the project.
 ## Youtube
https://youtu.be/iJZo6lOmg8Q
