using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using KModkit;
using UnityEngine;
public class GenreRecreationScript : MonoBehaviour {
	static int moduleIdCounter = 1;
	int moduleId;
	public KMAudio Audio;
	public KMBombModule Module;
	public AudioSource audioSource;
	public KMSelectable[] SettingButtons;
	public KMSelectable MasterSwitch;
	public KMSelectable[] SwitchButtons;
	public KMSelectable[] MainBackgrounds;
	public TextMesh[] SettingTexts;
	public TextMesh GenreText;
	public GameObject[] TrackTexts;
	public GameObject[] Casings;
	public KMSelectable BackButton;
	public GameObject Cursor;
	public GameObject CursorHolder;
	Vector3 TitlePosition = new Vector3(-0.0303f, 0.012f, 0.0542f);
	Vector3 GridMainPageScale = new Vector3(0.0693f, 1f, 0.0223f);
	Vector3 GridMainPagePosition = new Vector3(0.078f, -0.01f, 0377f);
	Vector3 GridSequencerPageScale = new Vector3(0.1556f, 1f, 0.116f);
	Vector3 GridSequencerPagePostition = new Vector3(0.078f, -0.01f, 0.0377f);
	bool[] SwitchButtonStates = new bool[]{true, true, true, true};
	//[Genre name part][VST Bank][Small number]
    // 1    Cyber  Electro     Bass
    // 2    Hyper- Rush        Trance
    // 3    Hard   Colour      House
    // 4    Deep   Pop         Dance
    // 5    Bit-   Funk        Fusion

    // 1    Hi-    Sonic       Symptom
    // 2    Drum   Show        Spin
    // 3    Flash  Synk        & Crash
    // 4    Auto   Delta       Pulse
    // 5    Über   Simon       Cipher

    // 1    Neo    Cortex      Stack
    // 2    Off-   30k         Dash 
    // 3    Drop   Heart       Whiplash
    // 4    Lo-    Liquid      Murder
    // 5    99-    Progressive Craftstep

    // 1    Speed  Duster      Trap
    // 2    Break  Wave        Pride
    // 3    Jump   Sound       Beats
    // 4    Acid   Soul        Swing
    // 5    Retro  Concrete    Pop
	
    // 1    Sun-   Room        Key
    // 2    Ink-   Urban       Slab
    // 3    Micro  Indie       Burst
    // 4    Out    Tune        Synchro
    // 5    Mix-   Blast       Shot

	string[][][] AppendixBEATS = new string[][][]{
		//Prefix
		new string[][]{
			//Unused 0th index
			new string[]{},
			//Bank 1
			new string[]{
				"Unused0thIndex", "Cyber ", "Hyper-", "Hard ", "Deep ", "Bit-"
			},
			//Bank 2
			new string[]{
				"Unused0thIndex", "Hi-", "Drum ", "Flash ", "Auto ", "Über "
			},
			//Bank 3
			new string[]{
				"Unused0thIndex", "Neo ", "Off-", "Drop ", "Lo-", "99-"
 				
			},
			//Bank 4
			new string[]{
				"Unused0thIndex", "Speed ", "Break ", "Jump ", "Acid ", "Retro "
			},
			//Bank 5
			new string[]{
				"Unused0thIndex", "Sun-", "Ink-", "Micro ", "Out ", "Mix-"
			},
		},
		//Adjectives
		new string[][]{
			//Unused 0th index
			new string[]{},
			//Bank 1
			new string[]{
				"Unused0thIndex", "Electro ", "Rush ", "Colour ", "Pop ", "Funk "
			},
			//Bank 2
			new string[]{
				"Unused0thIndex", "Sonic ", "Show ", "Synk ", "Delta ", "Simon "
			},
			//Bank 3
			new string[]{
				"Unused0thIndex", "Cortex ", "30k ", "Heart ", "Liquid ", "Progressive "
			},
			//Bank 4
			new string[]{
				"Unused0thIndex", "Duster ", "Wave ", "Sound ", "Soul ", "Concrete "
			},
			//Bank 5
			new string[]{
				"Unused0thIndex", "Room ", "Urban ", "Indie ", "Tune ", "Blast "
			},
		},
		//Style
		new string[][]{
			//Unused 0th index
			new string[]{},
			//Bank 1
			new string[]{
				"Unused0thIndex", "Bass", "Trance", "House", "Dance", "Fusion"
			},
			//Bank 2
			new string[]{
				"Unused0thIndex", "Symptom", "Spin", "& Crash", "Pulse", "Cipher"
			},
			//Bank 3
			new string[]{
				"Unused0thIndex", "Stack", "Dash", "Whiplash", "Murder", "Craftstep"
			},
			//Bank 4
			new string[]{
				"Unused0thIndex", "Trap", "Pride", "Beats", "Swing", "Pop"
			},
			//Bank 5
			new string[]{
				"Unused0thIndex", "Key", "Slab", "Burst", "Synchro", "Shot"
			},
		}
	};
	void Awake(){
		moduleId = moduleIdCounter++;
		SettingButtons[0].OnInteract += delegate(){SettingTexts[0].text = (int.Parse(SettingTexts[0].text) > 5 ? int.Parse(SettingTexts[0].text) - 5 : 5).ToString(); return false;};
		SettingButtons[1].OnInteract += delegate(){SettingTexts[0].text = (int.Parse(SettingTexts[0].text) + 5).ToString(); return false;};
		SettingButtons[2].OnInteract += delegate(){SettingTexts[1].text = (int.Parse(SettingTexts[1].text) > 1 ? int.Parse(SettingTexts[1].text) - 1 : 1).ToString(); GenerateButtonGrids(); return false;};
		SettingButtons[3].OnInteract += delegate(){
			SettingTexts[1].text = (int.Parse(SettingTexts[1].text) < Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) ? int.Parse(SettingTexts[1].text) + 1 : Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1)).ToString();
			GenerateButtonGrids();
			return false;};
		SettingButtons[4].OnInteract += delegate(){
			SettingTexts[0].text = int.Parse(SettingTexts[2].text) > 2 ? (5 * (int)Math.Round((float)int.Parse(SettingTexts[0].text) / 10f)).ToString() : SettingTexts[0].text;
			SettingTexts[2].text = (Math.Log(int.Parse(SettingTexts[2].text), 2) >= 2 ? Math.Pow(2, (Math.Log(int.Parse(SettingTexts[2].text), 2) - 1)) : 2).ToString();
			SettingTexts[1].text = (int.Parse(SettingTexts[1].text) > Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) ? Math.Pow(2, (int)Math.Log(int.Parse(SettingTexts[2].text), 2) + 1) : int.Parse(SettingTexts[1].text)).ToString();
			GenerateButtonGrids();
			return false;};
		SettingButtons[5].OnInteract += delegate(){
			SettingTexts[0].text = int.Parse(SettingTexts[2].text) < 16 ? (2 * int.Parse(SettingTexts[0].text)).ToString() : SettingTexts[0].text;
			SettingTexts[2].text = (Math.Log(int.Parse(SettingTexts[2].text), 2) <= 3 ? Math.Pow(2, (Math.Log(int.Parse(SettingTexts[2].text), 2) + 1)) : 16).ToString();
			GenerateButtonGrids();
			return false;};
			Button.SharedMats = ButtonMats;
		//Clicking a "MainBackground" takes you to the sequencer page where you can edit that track
		for(int i = 0; i < 4; i++)
		{
			int j = i;
			MainBackgrounds[j].OnInteract += delegate(){
				Casings[0].SetActive(false);
				Casings[1].SetActive(true);
				TrackTexts[j].transform.localPosition = TitlePosition;
				TrackTexts[j].transform.localScale = new Vector3(1.25f, 1.25f, 1f);
				for(int k = 0; k < 4; k++)
				{
					ButtonHolders[k].SetActive(j == k);
					TrackTexts[k].SetActive(j == k);
				}
				ButtonHolders[j].transform.localScale = GridSequencerPageScale;
				ButtonHolders[j].transform.localPosition = GridSequencerPagePostition;
				//Add all the buttons in the relevant button grid to the module's KMSelectable children to make them interactable
				foreach(List<Button> row in ButtonGrids[j])
				{
					List<Button> nullLessRow = row.Where(x => x.gameObject != null).ToList<Button>();
					ModuleSelectable.Children = ModuleSelectable.Children.Concat(nullLessRow.Select(x => x.gameObject.GetComponent<KMSelectable>())).ToArray();
				}
				ModuleSelectable.UpdateChildrenProperly();
				CursorHolder.transform.localPosition = new Vector3(0.078f, -0.01f, 0.035f);
				CursorHolder.transform.localScale = GridSequencerPageScale;
				return false;
			};
			SwitchButtons[j].OnInteract += delegate(){
				if(playCoroutine != null)
				{
					SwitchButtonStates[j] = !SwitchButtonStates[j];
					Cursors[j].SetActive(SwitchButtonStates[j]);
					SwitchButtons[j].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = SwitchButtonStates[j] ? IconMats[1] : IconMats[0];
				}
				return false;
			};
		}
		//Appears on the sequencer page and takes user back to main page
		BackButton.OnInteract += delegate(){
			Casings[0].SetActive(true);
			Casings[1].SetActive(false);
			float[] TextXScale = new float[]{1f, 0.7375f, 1f, 0.8375f};
			int ChildrenIndex = -1;
			for(int i = 0; i < 4; i++)
			{
				if(ButtonHolders[i].activeSelf)
				{
					ChildrenIndex = i;
				}
			}
			//Remove buttons from the module's KMSelectable children so that they're not interactable while on the main page
			ModuleSelectable.Children = ModuleSelectable.Children.Where(x => !x.name.Contains("SequencerButton")).ToArray();
			ModuleSelectable.UpdateChildrenProperly();
			for(int i = 0; i < 4; i++)
			{
				ButtonHolders[i].SetActive(true);
				ButtonHolders[i].transform.localPosition = new Vector3(0.0744f, -0.01f, 0.0348f - (i * 0.0281f));
				TrackTexts[i].SetActive(true);
				TrackTexts[i].transform.localPosition = new Vector3(-0.0215f, 0.012f, 0.0236f - (i * 0.0281f));
				TrackTexts[i].transform.localScale = new Vector3(TextXScale[i], 1.25f, 1f);
				ButtonHolders[i].transform.localScale = GridMainPageScale;
			}
			CursorHolder.transform.localPosition = new Vector3(0.0744f, -0.01f, 0.035f);
			CursorHolder.transform.localScale = new Vector3(GridMainPageScale.x, GridMainPageScale.y, 0.11f);
			return false;
		};
		MasterSwitch.OnInteract += delegate(){
			if(!moduleSolved)
			{
				SwitchButtonStates = Check();
			}
			if(playCoroutine == null)
			{
				//Set each switch button's icon to the relevant one
				for(int i = 0; i < 4; i++)
				{
					SwitchButtons[i].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = SwitchButtonStates[i] ? IconMats[1] : IconMats[0];
					Cursors[i].SetActive(true);
				}
				MasterSwitch.transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().material = IconMats[1];
				playCoroutine = StartCoroutine(PlayRoutine());
			}
			else
			{
				//turn each switch button's icon off
				for(int i = 0; i < 4; i++)
				{
					SwitchButtons[i].transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().sharedMaterial = IconMats[0];
					Cursors[i].SetActive(false);
				}
				MasterSwitch.transform.Find("SwitchIcon").gameObject.GetComponent<Renderer>().material = IconMats[0];
				StopCoroutine(playCoroutine);
				playCoroutine = null;
			}
			return false;
		};
		selectedSounds = new AudioClip[][]{LeadPianoSounds, ChordsPianoSounds, BassPianoSounds, AcouDrumsSounds};
		soundsByType = new AudioClip[][][]{
		//Lead sounds
		new AudioClip[][]{null, TrumpetSounds, VocalistSounds, CleanGuitSounds, CleanGuitSounds, CleanGuitSounds},
		//Chords sounds
		new AudioClip[][]{null, ClarinetSounds, ChordsPianoSounds, DistGuitSounds, OrganSounds, DistGuitSounds},
		//Bass sounds
		new AudioClip[][]{null, UprightSounds, BassGuitSounds, BassGuitSounds, BassGuitSounds, BassGuitSounds},
		//Drums sounds
		new AudioClip[][]{null, AcouDrumsSounds, ElecDrumsSounds, AcouDrumsSounds, AcouDrumsSounds, AcouDrumsSounds}
		};
	}
	KMSelectable ModuleSelectable;
	public GameObject SequencerButton;
	public GameObject[] ButtonHolders;
	public Material[] ButtonMats;
	public Material[] IconMats;
	public AudioClip[] TrumpetSounds;
	public AudioClip[] VocalistSounds;
	public AudioClip[] CleanGuitSounds;
	public AudioClip[] LeadPianoSounds;
	public AudioClip[] ClarinetSounds;
	public AudioClip[] OrganSounds;
	public AudioClip[] DistGuitSounds;
	public AudioClip[] ChordsPianoSounds;
	public AudioClip[] BassGuitSounds;
	public AudioClip[] UprightSounds;
	public AudioClip[] BassPianoSounds;
	public AudioClip[]AcouDrumsSounds;
	public AudioClip[] ElecDrumsSounds;
	AudioClip[][][] soundsByType;
	bool moduleSolved = false;
	bool solveOnNextLoop = false;
	AudioClip[][] selectedSounds;
	Coroutine playCoroutine;
	public class Button {
		public static Material[] SharedMats;
		public GameObject gameObject;
		public AudioClip sound;
		private bool _state = false;
		public bool state{
			get
			{return _state;}
			set
			{
				_state = value;
				gameObject.GetComponent<Renderer>().material = SharedMats[value ? 1 : 0];
			}
		}
	}
	GameObject[] Cursors = new GameObject[4];
	int[] CorrectBanks = new int[4];
	void Start () {
		ModuleSelectable = GetComponent<KMSelectable>();
		for(int i = 0; i < 4; i++)
		{
			ButtonGrids[i] = new List<List<Button>>();
			ButtonHolders[i].transform.localPosition = new Vector3(0.0744f, -0.01f, 0.0348f - (i * 0.0281f));
			ButtonHolders[i].transform.localScale = GridMainPageScale;
			Cursors[i] = Instantiate(Cursor, ButtonHolders[i].transform);
			Cursors[i].SetActive(false);
		}
		CursorHolder.transform.localPosition = new Vector3(0.0744f, -0.01f, 0.035f);
		CursorHolder.transform.localScale = new Vector3(GridMainPageScale.x, GridMainPageScale.y, 0.11f);
		GenerateButtonGrids();
		int sum = 0;
		GenreText.text = "";
		for(int i = 0; i < 3; i++)
		{
			//The correct bank for the first 3 tracks is just the bank number, so pick a bank and assign its number to the relevant index of CorrectBanks
			CorrectBanks[i] = UnityEngine.Random.Range(1, 6);
			int subNumber = UnityEngine.Random.Range(1, 6);
			GenreText.text = AppendixBEATS[-i + 2][CorrectBanks[i]][subNumber] + GenreText.text;
			//Because the sum of the subnumbers is used to determine the drum bank
			sum += subNumber;
		}
		CorrectBanks[3] = sum == 3 || sum == 8 || sum == 13 ? 1 :
						sum == 4 || sum == 10 || sum == 14 || sum == 15 ? 2 :
						sum == 5 || sum == 9 ? 3 :
						sum == 6 || sum == 7 ? 4 : 5;
		Log($"The genre name is {GenreText.text}.");
		Log($"The correct banks for each track from top to bottom are {String.Join(", ", CorrectBanks.Select(x => x.ToString()).ToArray())}.");
	}
	string buttonSpacing;
	float Hsteps;
	List<List<Button>>[] ButtonGrids = new List<List<Button>>[4];
	void GenerateButtonGrid(int RowCount, int parent)
	{
		buttonSpacing = "";
		if(int.Parse(SettingTexts[2].text) == 2)
		{
			buttonSpacing = "bbbb bbbb";
			for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
			{
				buttonSpacing += " bbbb bbbb";
			}
		}
		else if(int.Parse(SettingTexts[2].text) == 4)
		{
			buttonSpacing = "bbbb";
			for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
			{
				buttonSpacing += " bbbb";
			}
		}
		else if(int.Parse(SettingTexts[2].text) == 8)
		{
			if(int.Parse(SettingTexts[1].text) % 3 == 0)
			{
				buttonSpacing = "bbb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 3); i++)
				{
					buttonSpacing += " bbb";
				}
			}
			else
			{
				buttonSpacing = "bb";
				for(int i = 1; i < int.Parse(SettingTexts[1].text); i++)
				{
					buttonSpacing += " bb";
				}
			}
		}
		else
		{
			if(int.Parse(SettingTexts[1].text) % 3 == 0)
			{
				buttonSpacing = "bbb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 3); i++)
				{
					buttonSpacing += " bbb";
				}
			}
			else if (int.Parse(SettingTexts[1].text) % 2 == 0)
			{
				buttonSpacing = "bb";
				for(int i = 1; i < (int)(int.Parse(SettingTexts[1].text) / 2); i++)
				{
					buttonSpacing += " bb";
				}
			}
			else
			{
				for(int i = 0; i < int.Parse(SettingTexts[1].text); i++)
				{
					buttonSpacing += "b";
				}
			}
		}

		//Work out how many horizontal "steps" are needed for the button grid; a button takes up 4 steps, a space takes 1
		Hsteps = (4 * buttonSpacing.Count(c => c == 'b'))+(buttonSpacing.Count(c => c == ' '));
		foreach(List<Button> list in ButtonGrids[parent])
		{
			foreach(Button button in list)
			{
				//So that the module selectable's children list doesn't become overwhelmed with missing gameobjects
				if(button.gameObject != null)
				{
					ModuleSelectable.Children = ModuleSelectable.Children.Where(x => x != button.gameObject.GetComponent<KMSelectable>()).ToArray();
				}
				Destroy(button.gameObject);
			}
		}
		ModuleSelectable.UpdateChildrenProperly();
		//Populate each row in the grid with appropriately-spaced buttons
		for(int j = 0; j < RowCount; j++)
		{
			List<Button> ButtonList;
			if(j < ButtonGrids[parent].Count)
			{
				ButtonList = ButtonGrids[parent][j];
			}
			else
			{
				ButtonList = new List<Button>();
				ButtonGrids[parent].Add(ButtonList);
			}
			int place = 0;
			//Place in buttonList
			int buttonListPlace = 0;
			for(int i = 0; i < Hsteps;)
			{
				if(buttonSpacing[place] != 'b' && buttonSpacing[place] != ' ')
				{
					return;
				}
				else if(buttonSpacing[place] == 'b')
				{
					GameObject currentButton = Instantiate(SequencerButton, ButtonHolders[parent].transform);
					currentButton.GetComponent<KMSelectable>().Parent = ModuleSelectable;
					//Give the button objects in ButtonList the new gameObjects
					//Done this way so that changing the time signature doesn't delete any inputted music because the "state" field in each button object stores it
					if(buttonListPlace < ButtonList.Count)
					{
						ButtonList[buttonListPlace].gameObject = currentButton;
						ButtonList[buttonListPlace].sound = selectedSounds[parent][j];
					}
					else
					{
						ButtonList.Add(new Button{gameObject = currentButton, sound = selectedSounds[parent][j]});
					}
					currentButton.transform.localPosition = new Vector3(1f - ((float)(i + 2)/(float)Hsteps), 0.01f, 1f - ((float)j + 0.5f)/(float)RowCount);
					currentButton.transform.localScale = new Vector3(70f/Hsteps, 1, 17f/RowCount);
					
					Button ButtonObj = ButtonList[buttonListPlace < ButtonList.Count ? buttonListPlace : ButtonList.Count - 1];

					currentButton.GetComponent<KMSelectable>().OnInteract += delegate(){
						if(!ButtonObj.state)
						{
							Audio.PlaySoundAtTransform(ButtonObj.sound.name, ModuleSelectable.transform);
						}
						ButtonObj.state = !ButtonObj.state;
						return false;
					};
					currentButton.GetComponent<Renderer>().material = ButtonMats[ButtonObj.state ? 1 : 0];
					i += 4;
					place++;
					buttonListPlace++;
				}
				else
				{

					i += 1;
					place++;
				}
			}
		}
	}
	void GenerateButtonGrids()
	{
		GenerateButtonGrid(18, 0);
		GenerateButtonGrid(18, 1);
		GenerateButtonGrid(18, 2);
		GenerateButtonGrid(9, 3);
	}
	IEnumerator PlayRoutine()
	{
		while(true)
		{
			//How many characters along the buttonSpacing string the cursor is
			int currentIndex = 0;
			List<AudioClip> soundsToPlay = new List<AudioClip>();
			for(int i = 0; i < 4; i++)
			{
				Cursors[i].transform.localPosition = new Vector3(1 - (2 / Hsteps), 0.0218f, 0.5f);
				Cursors[i].transform.localScale = new Vector3(0.4f / Hsteps, 1f, 0.1f);
				foreach(List<Button> row in ButtonGrids[i])
				{
					if(row[currentIndex].state && SwitchButtonStates[i])
					{
						soundsToPlay.Add(row[currentIndex].sound);
					}
				}
			}
			StartCoroutine(StackPlayAndDestroy(soundsToPlay));
			yield return new WaitForSeconds(
				int.Parse(SettingTexts[2].text) == 2 ? 60f / (8 * (float)int.Parse(SettingTexts[0].text)) :
				int.Parse(SettingTexts[2].text) == 4 ? 60f / (4 * (float)int.Parse(SettingTexts[0].text)) :
				int.Parse(SettingTexts[2].text) == 8 ? int.Parse(SettingTexts[1].text) % 3 == 0 ? 60f / (float)int.Parse(SettingTexts[0].text) : 60f / (2 * (float)int.Parse(SettingTexts[0].text)) :
				60f / (float)int.Parse(SettingTexts[0].text)
				);
			while(currentIndex + 1 < buttonSpacing.Length)
			{
				currentIndex++;
				if(buttonSpacing[currentIndex] == 'b')
				{
					string pastChars = buttonSpacing.Substring(0, currentIndex);
					soundsToPlay = new List<AudioClip>();
					for(int i = 0; i < 4; i++)
					{
						Cursors[i].transform.localPosition = new Vector3(1 - (((4 * pastChars.Count(c => c == 'b')) + pastChars.Count(c => c == ' ') + 2) / Hsteps), 0.0218f, 0.5f);
						Cursors[i].transform.localScale = new Vector3(0.4f / Hsteps, 1f, 0.1f);
						foreach(List<Button> row in ButtonGrids[i])
						{
							if(row[currentIndex - pastChars.Count(c => c == ' ')].state && SwitchButtonStates[i])
							{
								soundsToPlay.Add(row[currentIndex - pastChars.Count(c => c == ' ')].sound);
							}
						}
					}
					StartCoroutine(StackPlayAndDestroy(soundsToPlay));
					yield return new WaitForSeconds(
						int.Parse(SettingTexts[2].text) == 2 ? 60f / (8 * (float)int.Parse(SettingTexts[0].text)) :
						int.Parse(SettingTexts[2].text) == 4 ? 60f / (4 * (float)int.Parse(SettingTexts[0].text)) :
						int.Parse(SettingTexts[2].text) == 8 ? int.Parse(SettingTexts[1].text) % 3 == 0 ? 60f / (float)int.Parse(SettingTexts[0].text) : 60f / (2 * (float)int.Parse(SettingTexts[0].text)) :
						60f / (float)int.Parse(SettingTexts[0].text)
						);
				}
			}
			if(!moduleSolved)
			{
				bool[] checkArray = Check();
				if(checkArray != null)
				{
					if(checkArray[0] && checkArray[1] && checkArray[2] && checkArray[3])
					{
						solveOnNextLoop = true;
						selectedSounds = new AudioClip[][]{soundsByType[0][CorrectBanks[0]], soundsByType[1][CorrectBanks[1]], soundsByType[2][CorrectBanks[2]], soundsByType[3][CorrectBanks[3]]};
						GenerateButtonGrids();
					}
				}
			}
		}
	}
	IEnumerator StackPlayAndDestroy(List<AudioClip> clips)
	{
		AudioClip clip = StackClips(clips);
		if(clip != null)
		{
			audioSource.PlayOneShot(clip);
			yield return new WaitForSeconds(clip.length + 0.1f);
			Destroy(clip);
		}
	}
	AudioClip StackClips(List<AudioClip> clips)
	{
		//An AudioClip can be converted neatly into an array of floats.
		//This method takes each AudioClip, turns it into a float array, then adds them all into a combined float array.
		//It then clamps the floats in the combined array to between -1 and 1 to prevent clipping before converting the combined array back into an AudioClip.
		if(clips.Count == 0)
		{
			return null;
		}
		int channels = 2;
		int longestClipLength = 0;
		//Find the number of samples in the longest clip so we know how long to make the combined array
		foreach (AudioClip clip in clips)
		{
			if(clip.samples > longestClipLength)
			{
				longestClipLength = clip.samples;
			}
		}
		//This is the float array in which we will add together each sample
		//It's longestClipLength * channels because the samples from each channel are interlaced
		float[] combinedData = new float[longestClipLength * channels];
		//Add each sample from each clip to the combined array
		foreach(AudioClip clip in clips)
		{
			//Initialise a new float array ready to receive the floats from the current AudioClip
			float[] clipData = new float[clip.samples * clip.channels];
			//Put the floats from the current AudioClip inside
			clip.GetData(clipData, 0);
			//Add each element from clipData to combinedData until we run out of clipData
			for(int i = 0; i < clipData.Length; i++)
			{
				combinedData[i] += clipData[i];
			}
		}
		//Clamp the floats between -1 and 1 to prevent clipping
		for(int i = 0; i < combinedData.Length; i++)
		{
			combinedData[i] = Mathf.Clamp(combinedData[i], -1f, 1f);
		}
		AudioClip finalClip = AudioClip.Create("CombinedAudio", longestClipLength, channels, 48000, false);
		finalClip.SetData(combinedData, 0);
		return finalClip;
	}
	bool[] Check()
	{
		if(solveOnNextLoop)
		{
			Module.HandlePass();
			moduleSolved = true;
			Log("Module solved.");
			return new bool[]{true, true, true, true};
		}
		bool[] tracksCorrect = new bool[4];
		bool trackCorrect;
		//Check Lead track
		trackCorrect = true;
		switch(CorrectBanks[0])
		{
			case 1:
				//The Lead instrument is a horn, meaning it can play only one note at a time, and at least 5 different notes must appear in this track.
				trackCorrect = CountNotesPerColumn(ButtonGrids[0]).All(x => x == 0 || x == 1) && CountOccupiedRows(ButtonGrids[0]) >= 5;
				break;
			case 2:
				//The Lead instrument is a vocal duet. The vocalists cannot sing too rapidly, so occupied columns must have at least one empty column between them,
				//and all columns must contain either 2 notes or no notes. Occupied columns must have no more than 5 columns between them, including when the bar loops around.
				List<int> gapLengths = CountGapLengthsBWOccupiedColumns(ButtonGrids[0], true);
				trackCorrect = gapLengths.All(x => x >= 1 && x <= 5) && gapLengths.Count > 0 && CountNotesPerColumn(ButtonGrids[0]).All(x => x == 0 || x == 2);
				break;
			case 3:
				//The Lead instrument is an electric guitar. It may only play notes from the C blues scale, and it may only play a maximum of one note at a time. At least 30% of columns in this track must be occupied.
				int[] notesPerRow = CountNotesPerRow(ButtonGrids[0]);
				int[] notesPerColumn = CountNotesPerColumn(ButtonGrids[0]);
				for(int i = 0; i < notesPerRow.Length; i++)
				{
					if(!new int[]{0, 3, 5, 8, 10, 11, 12, 15, 17}.Contains(i) && notesPerRow[i] != 0)
					{
						trackCorrect = false;
					}
				}
				trackCorrect = notesPerColumn.All(x => x == 0 || x == 1) && Mathf.RoundToInt(100 * (float)CountOccupiedColumns(ButtonGrids[0]) / (float)NumberOfColumns()) >= 30 ? trackCorrect : false;
				break;
			case 4:
				//At most, 50% of the columns in the Lead track may be occupied. Where possible, at least 3 columns must be occupied. Where 3 columns exceeds 50%, as many columns as possible should be occupied without exceeding 50%.
				int cols = NumberOfColumns();
				int occupiedColumns = CountOccupiedColumns(ButtonGrids[0]);
				if(cols < 6 && (occupiedColumns != Mathf.FloorToInt(cols / 2)))
				{
					trackCorrect = false;
				}
				else if(cols >= 6 && (Mathf.RoundToInt(100 * (float)occupiedColumns / (float)NumberOfColumns()) > 50 || occupiedColumns < 3))
				{
					trackCorrect = false;
				}
				break;
			case 5:
				//Columns in the Lead track must alternate between occupied and empty, beginning with whichever.
				notesPerColumn = CountNotesPerColumn(ButtonGrids[0]);
				bool? workingBool = null;
				foreach(int n in notesPerColumn)
				{
					if(workingBool == (n == 0))
					{
						trackCorrect = false;
					}
					workingBool = n == 0;
				}
				break;
		}
		tracksCorrect[0] = trackCorrect;

		//Check Chords track
		trackCorrect = true;
		switch(CorrectBanks[1])
		{
			case 1:
				//The Chords track must have at most one instance of a note or chord at the start of a group, and at least 2 instances of at least 3 notes stacked together. No major or minor triads are allowed in this track.
				int workingInt = 0;
				int[] notesPerColumn = CountNotesPerColumn(ButtonGrids[1]);
				foreach(int i in GetColumnsAtTheStartOfGroups())
				{
					if(notesPerColumn[i] != 0)
					{
						workingInt += 1;
					}
				}
				if(workingInt > 1)
				{
					trackCorrect = false;
					break;
				}
				int atLeast3NotesStackedCount = 0;
				foreach(int i in OccupiedColumnIndices(ButtonGrids[1]))
				{
					if(notesPerColumn[i] >= 3)
					{
						atLeast3NotesStackedCount++;
					}
					if(IsMajorOrMinorChord(GetNotesFromColumnOfGrid(ButtonGrids[1], i)))
					{
						trackCorrect = false;
						break;
					}
				}
				if(atLeast3NotesStackedCount < 2)
				{
					trackCorrect = false;
				}
				break;
			case 2:
				//Any number of columns in the Chords track may be occupied, as long as there are exactly 2 unique column configurations(discluding empty columns), both of which must be either a major or minor triad.
				List<int[]> seenConfigs = new List<int[]>();
				foreach(int i in OccupiedColumnIndices(ButtonGrids[1]))
				{
					if(!seenConfigs.Any(c => c.SequenceEqual(GetNotesFromColumnOfGrid(ButtonGrids[1], i))))
					{
						seenConfigs.Add(GetNotesFromColumnOfGrid(ButtonGrids[1], i));
					}
				}
				if(seenConfigs.Count != 2)
				{
					trackCorrect = false;
					break;
				}
				foreach(int[] chord in seenConfigs)
				{
					if(!IsMajorOrMinorChord(chord))
					{
						trackCorrect = false;
					}
				}
				break;
			case 3:
				//The Chords instrument is a distorted electric guitar. For this track, every column at the start of a group, as well as exactly one other column per group, must be occupied.
				int[] columnsAtGroupStarts = GetColumnsAtTheStartOfGroups();
				int[] occupiedColumnIndices = OccupiedColumnIndices(ButtonGrids[1]);
				if(occupiedColumnIndices.Length != (columnsAtGroupStarts.Length * 2))
				{
					trackCorrect = false;
					break;
				}
				for(int i = 0; i < columnsAtGroupStarts.Length; i++)
				{
					if(occupiedColumnIndices[i * 2] != columnsAtGroupStarts[i])
					{
						trackCorrect = false;
					}
				}
				break;
			case 4:
				//The Chords instrument is an electric organ, and it must only play major or minor triads. There should be at least one occupied column per group, but all columns at the start of a group in this track should be empty.
				columnsAtGroupStarts = GetColumnsAtTheStartOfGroups();
				occupiedColumnIndices = OccupiedColumnIndices(ButtonGrids[1]);
				int colsPerGroup = GetColumnsPerGroup();
				int groupNumber = 0;
				if(occupiedColumnIndices.Length < columnsAtGroupStarts.Length)
				{
					trackCorrect = false;
					break;
				}
				foreach(int i in occupiedColumnIndices)
				{
					if(columnsAtGroupStarts.Contains(i))
					{
						trackCorrect = false;
						break;
					}
					if(!IsMajorOrMinorChord(GetNotesFromColumnOfGrid(ButtonGrids[1], i)))
					{
						trackCorrect = false;
						break;
					}
					if(i < colsPerGroup * groupNumber || i >= colsPerGroup * (groupNumber + 1))
					{
						trackCorrect = false;
						break;
					}
					groupNumber++;
				}
				break;
			case 5:
				//The Chords instrument is a distorted electric guitar. It must only play power chords, and at least 40% of columns must be occupied.
				if(Mathf.RoundToInt(100 * (float)CountOccupiedColumns(ButtonGrids[1]) / (float)NumberOfColumns()) < 40)
				{
					trackCorrect = false;
					break;
				}
				foreach(int i in OccupiedColumnIndices(ButtonGrids[1]))
				{
					if(!IsPowerChord(GetNotesFromColumnOfGrid(ButtonGrids[1], i)))
					{
						trackCorrect = false;
						break;
					}
				}
				break;
		}
		tracksCorrect[1] = trackCorrect;

		//Check Bass track
		trackCorrect = true;
		switch(CorrectBanks[2])
		{
			case 1:
				//Occupied columns in the Bass track must be evenly spaced. At least 3 columns should be occupied.
				if(CountOccupiedColumns(ButtonGrids[2]) < 3)
				{
					trackCorrect = false;
					break;
				}
				List<int> gapLengths = CountGapLengthsBWOccupiedColumns(ButtonGrids[2], true);
				//Skip the first index to ignore wraparound
				for(int i = 1; i < gapLengths.Count; i++)
				{
					if(gapLengths[i] != gapLengths[1])
					{
						trackCorrect = false;
						break;
					}
				}
				int[] occupiedColIndices = OccupiedColumnIndices(ButtonGrids[2]);
				//Check if there are any empty columns that could still be occupied without breaking the current even spacing
				//If so, the track is invalid
				if(occupiedColIndices[0] > gapLengths[1] || gapLengths[0] - occupiedColIndices[0] > gapLengths[1])
				{
					trackCorrect = false;
				}
				break;
			case 2:
				//For each occupied column in the chords track, take the bottommost active note.
				//This is the set of notes allowed in the Bass track(notes on the same button of either track are taken as the same note).
				//At least 30% of columns should be occupied, and no column should contain more than one note.
				if(Mathf.RoundToInt(100 * (float)CountOccupiedColumns(ButtonGrids[2]) / (float)NumberOfColumns()) < 30)
				{
					trackCorrect = false;
					break;
				}
				List<int> allowedNotes = new List<int>();
				foreach(int i in OccupiedColumnIndices(ButtonGrids[1]))
				{
					allowedNotes.Add(GetNotesFromColumnOfGrid(ButtonGrids[1], i).Min());
				}
				foreach(int i in OccupiedColumnIndices(ButtonGrids[2]))
				{
					int[] columnNotes = GetNotesFromColumnOfGrid(ButtonGrids[2], i);
					if(columnNotes.Length > 1)
					{
						trackCorrect = false;
						break;
					}
					else if(columnNotes.Length == 1)
					{
						if(!allowedNotes.Contains(columnNotes[0]))
						{
							trackCorrect = false;
							break;
						}
					}
				}
				break;
			case 3:
				//At least 5 rows in the Bass track must be occupied.
				if(CountOccupiedRows(ButtonGrids[2]) < 5)
				{
					trackCorrect = false;
				}
				break;
			case 4:
				//In the Bass track, only the first column in odd-numbered groups may be occupied, and even-numbered groups must begin with an empty column. At least 50% of groups must contain an occupied column.
				//A little bit weird to implement because the odd-numbered groups are indexed at even indices and vice versa
				int[] notesPerColumn = CountNotesPerColumn(ButtonGrids[2]);
				int colsPerGroup = GetColumnsPerGroup();
				int[] columnsAtGroupStarts = GetColumnsAtTheStartOfGroups();
				int occupiedGroups = 0;
				for(int i = 0; i < columnsAtGroupStarts.Length; i++)
				{
					bool groupOccupied = false;
					for(int j = i * colsPerGroup; j < (i + 1) * colsPerGroup; j++)
					{
						if(notesPerColumn[j] != 0)
						{
							groupOccupied = true;
						}
					}
					if(groupOccupied)
					{
						occupiedGroups++;
					}
					//If the current group is ODD
					if(i % 2 == 0)
					{
						//If any columns other than the first in the group are occupied, the track is invalid
						for(int j = (i * colsPerGroup) + 1; j < ((i + 1) * colsPerGroup); j++)
						{
							if(notesPerColumn[j] != 0)
							{
								trackCorrect = false;
								break;
							}
						}
					}
					//If the current group is EVEN
					else
					{
						//If the first column in the group is occupied, the track is invalid
						if(notesPerColumn[i * colsPerGroup] != 0)
						{
							trackCorrect = false;
							break;
						}
					}
				}
				if(Mathf.RoundToInt(100 * (float)occupiedGroups / (float)columnsAtGroupStarts.Length) < 50)
				{
					trackCorrect = false;
				}
				break;
			case 5:
				//Every column in the Bass track must contain exactly one note.
				if(CountNotesPerColumn(ButtonGrids[2]).Any(x => x != 1))
				{
					trackCorrect = false;
				}
				break;
		}
		tracksCorrect[2] = trackCorrect;

		//Check Drums track
		//0. Kick
		//1. Snare
		//2. Closed Hi-Hat
		//3. Open Hi-Hat
		//4. Low Tom
		//5. Mid Tom
		//6. High Tom
		//7. Ride
		//8. Crash
		trackCorrect = true;
		switch(CorrectBanks[3])
		{
			case 1:
				//If the Drums use this bank, the top number of the time signature must be an odd number greater than 3. The ride cymbal must, and must only, appear at the start of every group.
				if(!(int.Parse(SettingTexts[1].text) > 3 && int.Parse(SettingTexts[1].text) % 2 == 1))
				{
					trackCorrect = false;
					break;
				}
				int[] columnsStartingGroups = GetColumnsAtTheStartOfGroups();
				if(!(columnsStartingGroups.All(x => GetNotesFromColumnOfGrid(ButtonGrids[3], x).Contains(7)) && CountNotesPerRow(ButtonGrids[3])[7] == columnsStartingGroups.Length))
				{
					trackCorrect = false;
				}
				break;
			case 2:
				//The snare Drum, if applicable, must, and must only, appear in the first column of every even-numbered group.
				int noOfGroups = GetColumnsAtTheStartOfGroups().Length;
				if(CountNotesPerRow(ButtonGrids[3])[1] != (noOfGroups % 2 == 0 ? noOfGroups / 2 : (noOfGroups - 1) / 2))
				{
					trackCorrect = false;
					break;
				}
				for(int i = 1; i < noOfGroups; i += 2)
				{
					if(i * GetColumnsPerGroup() < NumberOfColumns())
					{
						if(!GetNotesFromColumnOfGrid(ButtonGrids[3], i * GetColumnsPerGroup()).Contains(1))
						{
							trackCorrect = false;
							break;
						}
					}
				}
				break;
			case 3:
				//Columns containing a kick Drum must be evenly spaced, and there should be at least twice as many columns containing a closed and/or open hi-hat as there are columns containing a kick. At least 60% of columns in this track should be occupied.
				int[] kickDrumsRow = new int[NumberOfColumns()];
				List<int> kickDrumIndices = new List<int>();
				for(int i = 0; i < kickDrumsRow.Length; i++)
				{
					kickDrumsRow[i] = 0;
					if(ButtonGrids[3][0][i].state)
					{
						kickDrumsRow[i] = 1;
						kickDrumIndices.Add(i);
					}
				}
				List<int> kickDrumSpacing = CountGapLengths(kickDrumsRow, true);
				if(kickDrumSpacing.Count > 1)
				{
					for(int i = 1; i < kickDrumSpacing.Count; i++)
					{
						if(kickDrumSpacing[i] != kickDrumSpacing[1])
						{
							trackCorrect = false;
							break;
						}
					}
					//Check if there are any columns that could still contain a kick without breaking the current even spacing
					//If so, the track is invalid
					if(kickDrumIndices[0] > kickDrumSpacing[1] || kickDrumSpacing[0] - kickDrumIndices[0] > kickDrumSpacing[1])
					{
						trackCorrect = false;
						break;
					}
				}
				//Run an element-wise OR on the closed and open hi-hat rows, then check if the number of truths is twice as many as the number of kicks
				int hiHatCount = 0;
				for(int i = 0; i < kickDrumsRow.Length; i++)
				{
					if(ButtonGrids[3][2][i].state || ButtonGrids[3][3][i].state)
					{
						hiHatCount++;
					}
				}
				if(hiHatCount < 2 * kickDrumIndices.Count)
				{
					trackCorrect = false;
					break;
				}
				if(Mathf.Round(100 * (float)CountOccupiedColumns(ButtonGrids[3]) / (float)kickDrumsRow.Length) < 60)
				{
					trackCorrect = false;
				}
				break;
			case 4:
				//The Drums track must have at least one instance of two adjacent columns both containing the same tom drum.
				trackCorrect = false;
				int noOfCols = NumberOfColumns();
				int[] array = new int[noOfCols];
				for(int i = 4; i < 7; i++)
				{
					for(int j = 0; j < noOfCols; j++)
					{
						array[j] = ButtonGrids[3][i][j].state ? 1 : 0;
					}
					if(CountGapLengths(array, false).Contains(0))
					{
						trackCorrect = true;
					}
				}
				break;
			case 5:
				//At least 30% of all buttons in the Drums track must be bright.
				if(Mathf.RoundToInt(100 * (float)CountNotesPerColumn(ButtonGrids[3]).Sum() / (float)(NumberOfColumns() * ButtonGrids[3].Count)) < 30)
				{
					trackCorrect = false;
				}
				break;
		}
		tracksCorrect[3] = trackCorrect;

		return new bool[]{tracksCorrect[0], tracksCorrect[1], tracksCorrect[2], tracksCorrect[3]};
	}
	//Check if the set of notes creates a specific chord:
	//1. Subtract the same number from all the notes such that the lowest note becomes a 0
	//2. Take all the notes mod 12
	//3. After this, there will be only:
		//three shapes to check for that make the original set of notes a major chord: {0, 4, 7}, {0, 3, 8} and {0, 5, 9}
		//three shapes to check for that make the original set of notes a minor chord: {0, 3, 7}, {0, 4, 9} and {0, 5, 8}
		//two shapes to check for that make the original set of notes a power chord: {0, 7} and {0, 5}
	bool IsMajorOrMinorChord(int[] _notes)
	{
		if(_notes == null || _notes.Length < 3)
		{
			return false;
		}
		int[] notes = _notes.ToArray();
		//Lowest note in the array
		int lowestNote = notes.Min();
		//Subtract the lowest note from all the notes so that the lowest note becomes 0 without changing the shape, then take all notes mod 12
		for(int i = 0; i < notes.Length; i++)
		{
			notes[i] = (notes[i] - lowestNote) % 12;
		}
		notes = notes.Distinct().ToArray();
		if(notes.Length != 3)
		{
			return false;
		}
		Array.Sort(notes);
		return notes.SequenceEqual(new int[]{0, 4, 7}) || notes.SequenceEqual(new int[]{0, 3, 8}) || notes.SequenceEqual(new int[]{0, 5, 9}) ||
		notes.SequenceEqual(new int[]{0, 3, 7}) || notes.SequenceEqual(new int[]{0, 4, 9}) || notes.SequenceEqual(new int[]{0, 5, 8});
	}
	bool IsPowerChord(int[] _notes)
	{
		if(_notes == null || _notes.Length < 2)
		{
			return false;
		}
		int[] notes = _notes.ToArray();
		//Lowest note in the array
		int lowestNote = notes.Min();
		//Subtract the lowest note from all the notes so that the lowest note becomes 0 without changing the shape, then take all notes mod 12
		for(int i = 0; i < notes.Length; i++)
		{
			notes[i] = (notes[i] - lowestNote) % 12;
		}
		notes = notes.Distinct().ToArray();
		if(notes.Length != 2)
		{
			return false;
		}
		Array.Sort(notes);
		return notes.SequenceEqual(new int[]{0, 7}) || notes.SequenceEqual(new int[]{0, 5});
	}
	int[] GetNotesFromColumnOfGrid(List<List<Button>> grid, int column)
	{
		List<int> workingList = new List<int>();
		for(int i = 0; i < grid.Count; i++)
		{
			if(grid[i][column].state)
			{
				workingList.Add(i);
			}
		}
		return workingList.ToArray();
	}
	int[] GetColumnsAtTheStartOfGroups()
	{
		List<int> workingList = new List<int>();
		for(int i = 0; i < buttonSpacing.Length; i++)
		{
			if(buttonSpacing[i] == ' ')
			{
				workingList.Add(i - buttonSpacing.Remove(i).Count(c => c == ' '));
			}
		}
		workingList.Insert(0, 0);
		return workingList.ToArray();
	}
	int GetColumnsPerGroup()
	{
		if(!buttonSpacing.Contains(' '))
		{
			return buttonSpacing.Length;
		}
		int place = 0;
		while(buttonSpacing[place] == 'b' && (place + 1 < buttonSpacing.Length))
		{
			place++;
		}
		return place;
	}
	int NumberOfColumns()
	{
		return buttonSpacing.Count(c => c == 'b');
	}
	//Return a copy of the input grid where the row lengths are truncated to the number of currently visible columns on the module
	//This is because if the user enters notes towards the end of the bar and then decreases the number of columns so that said notes are no longer part of the bar,
	//the module still remembers them so that it can bring them back if the number of buttons is increased again.
	//However, we don't want these notes that aren't currently visible to be taken into account when the module checks our work.
	List<List<Button>> truncateGrid(List<List<Button>> grid)
	{
		int cols = NumberOfColumns();
		return grid.Select(x => x.Take(cols).ToList()).ToList();
	}
	int[] CountNotesPerColumn(List<List<Button>> grid)
	{
		int[] WorkingArray = new int[NumberOfColumns()];
		for(int i = 0; i < WorkingArray.Length; i++)
		{
			WorkingArray[i] = 0;
		}
		foreach(List<Button> row in truncateGrid(grid))
		{
			for(int i = 0; i < row.Count; i++)
			{
				WorkingArray[i] += row[i].state ? 1 : 0;
			}
		}
		return WorkingArray;
	}
	int CountOccupiedColumns(List<List<Button>> grid)
	{
		return CountNotesPerColumn(grid).Count(n => n != 0);
	}
	int[] OccupiedColumnIndices(List<List<Button>> grid)
	{
		List<int> workingList = new List<int>();
		int[] notesPerColumn = CountNotesPerColumn(grid);
		for (int i = 0; i < NumberOfColumns(); i++)
		{
			if(notesPerColumn[i] != 0)
			{
				workingList.Add(i);
			}
		}
		return workingList.ToArray();
	}
	int[] CountNotesPerRow(List<List<Button>> grid)
	{
		int[] WorkingArray = new int[grid.Count];
		List<List<Button>> truncatedGrid = truncateGrid(grid);
		for(int i = 0; i < grid.Count; i++)
		{
			int workingInt = 0;
			for(int j = 0; j < truncatedGrid[i].Count; j++)
			{
				workingInt += truncatedGrid[i][j].state ? 1 : 0;
			}
			WorkingArray[i] = workingInt;
		}
		return WorkingArray;
	}
	int CountOccupiedRows(List<List<Button>> grid)
	{
		return CountNotesPerRow(grid).Count(n => n != 0);
	}
	List<int> CountGapLengthsBWOccupiedColumns(List<List<Button>> grid, bool includeWraparound)
	{
		return CountGapLengths(CountNotesPerColumn(grid), includeWraparound);
	}
	List<int> CountGapLengths(int[] notesPerColumn, bool includeWraparound)
	{
		List<int> workingList = new List<int>();
		int place = 0;
		int workingInt = 0;
		while (notesPerColumn[place] == 0)
		{
			place++;
			workingInt++;
			if(!(place < notesPerColumn.Length))
			{
				return workingList;
			}
		}
		workingList.Add(workingInt);
		while(place < notesPerColumn.Length)
		{
			workingInt = 0;
			place++;
			if(!(place < notesPerColumn.Length))
			{
				workingList.Add(0);
				break;
			}
			while(notesPerColumn[place] == 0)
			{
				workingInt++;
				place++;
				if(!(place < notesPerColumn.Length))
				{
					break;
				}
			}
			workingList.Add(workingInt);
		}
		workingList[0] += workingList[workingList.Count - 1];
		workingList.RemoveAt(workingList.Count - 1);
		if(!includeWraparound)
		{
			workingList.RemoveAt(0);
		}
		return workingList;
	}
	void Log(string message)
	{
		Debug.Log($"[Genre Recreation #{moduleId}] {message}");
	}
}
