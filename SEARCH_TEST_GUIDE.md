# Search Functionality Test Guide

## How to Test the Fuzzy Search

### Test 1: Basic Search
1. Run the application
2. Type in the **Abbreviation** search box, for example: "UBK"
3. **Expected Result**:
- The English and German search boxes should automatically clear
   - Results should update in real-time as you type
   - Only items matching "UBK" in the AbbreviationName field should appear
   - Check Visual Studio Output window for debug messages:
     ```
     [Abbrev Search] Text: 'UBK'
     [Abbrev Search Async] Query: 'UBK'
     [Fuzzy Filter] Field: Abbreviation, Query: 'UBK', Items count: X
     [Fuzzy Filter] Found X results with score > 40
     [Fuzzy Filter] Updated UI with X results
     ```

### Test 2: Auto-Clear Other Search Boxes
1. Type "test" in the **Abbreviation** box
2. Then click on the **English Name** box and type "project"
3. **Expected Result**:
   - The Abbreviation and German boxes should be empty
   - Only English search should be active
   - Results should show items matching "project" in English name

### Test 3: Fuzzy Matching
1. Type a partial or misspelled term, e.g., "prjct" instead of "project"
2. **Expected Result**:
- Should still find results with similar terms
   - Items with fuzzy score > 40 will appear
   - Best matches appear first (sorted by score)

### Test 4: Empty Search
1. Clear all search boxes (delete all text)
2. **Expected Result**:
   - All items should be displayed
   - Debug output shows: `[Fuzzy Filter] Empty query, showing all results`

### Test 5: Switch Between Search Boxes
1. Type "abc" in Abbreviation box ¡ú Results update
2. Type "xyz" in English box ¡ú Abbreviation clears, Results update
3. Type "123" in German box ¡ú English clears, Results update
4. **Expected Result**:
   - Only one search box has content at any time
 - Results update immediately on each keystroke

## Common Issues and Solutions

### Issue: Search Not Working
**Check:**
1. Open Visual Studio Output window (View ¡ú Output)
2. Look for debug messages starting with `[Abbrev Search]`, `[English Search]`, etc.
3. If no messages appear, the event binding might not be working

**Solution:**
- Make sure `EventToCommandBehavior` is properly bound
- Rebuild the solution (Clean + Build)

### Issue: Multiple Search Boxes Have Content
**Check:**
- The `_isUpdatingQuery` flag prevents circular updates
- Verify that `OnAbbrevTextChanged`, etc. are being called

**Solution:**
- Check the debug output for the sequence of events
- Make sure the ViewModel is properly clearing other queries

### Issue: No Results Shown
**Check:**
1. Verify that `Items` collection has data
2. Check debug output for: `Items count: X`
3. Check fuzzy score threshold (currently 40)

**Solution:**
- Lower the score threshold in `ApplyFuzzyFilterAsync`:
  ```csharp
  .Where(x => x.Score > 30)  // Instead of 40
  ```

## Debug Output Reference

### Successful Search Flow:
```
[Abbrev Search] Text: 'ubk'
[Abbrev Search Async] Query: 'ubk'
[Fuzzy Filter] Field: Abbreviation, Query: 'ubk', Items count: 100
[Fuzzy Filter] Found 5 results with score > 40
[Fuzzy Filter] Updated UI with 5 results
```

### Auto-Clear Flow:
```
[English Search] Text: 'project'
[English Search Async] Query: 'project'
[Fuzzy Filter] Field: English, Query: 'project', Items count: 100
[Fuzzy Filter] Found 12 results with score > 40
[Fuzzy Filter] Updated UI with 12 results
```

### Empty Query Flow:
```
[Abbrev Search] Text: ''
[Abbrev Search Async] Query: ''
[Fuzzy Filter] Field: Abbreviation, Query: '', Items count: 100
[Fuzzy Filter] Empty query, showing all results
[Refresh All] Showing all 100 items
```

## Performance Notes

- **Fuzzy search** runs on a background thread (Task.Run)
- **UI updates** are marshaled to the main thread (MainThread.InvokeOnMainThreadAsync)
- **Maximum results**: Top 50 items with score > 40
- **Search algorithm**: Uses FuzzySharp Fuzz.Ratio for matching

## Toolbar Buttons

### Browse All Button
- **Icon**: Circular arrow (?)
- **Color**: Theme primary color
- **Action**: Clears all search boxes and shows all results

### Add Button
- **Icon**: Plus sign (+)
- **Color**: Theme accent color
- **Action**: Navigates to UBK Edit page

Both buttons should now be clearly visible with colored icons!
