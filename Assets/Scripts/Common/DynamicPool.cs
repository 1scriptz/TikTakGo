using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UltimateTicTacToe
{
	/// <summary>
	/// Fast pool that can be used to pool objects. Can be pre-initialized with arrays of type T using Init(T[])
	/// Use GetItem() to retrieve a free slot and then assign an object to the slot. You can cache the returned index from GetItem(int index) to free an item quickly
	/// Use FreeItem(int index) to do this. If caching of index is not viable, then use FreeItem(T object) instead. This is a bit slower, but can be more convenient
	/// IterateAndReturnItems(bool, out int) can be used to iterate over the pool and return the items
	/// </summary>
	public class DynamicPool<T> : IEnumerable<T>
	{
		public class LinkedElement {

			public int index = -1;
			public int next = -1;
			public int prev = -1;
			public int val = -1;
		}

		public T[] _elementBuffer;
		LinkedElement[] _freeSlotIndices;
		public LinkedElement[] _usedSlotIndices;
		/// <summary>
		/// T is the element, int =>  index of the element in the occupied slot 
		/// 
		/// </summary>
		Dictionary<T, int> _elementLocationDictionary = new Dictionary<T, int>();
		public int _lastFreeSlotIndex = -1;
		public int _lastUsedSlotIndex = -1;
		public int MaxSize { get; private set;}
		int _freeSlotCount = 0;
		public int UsedSlotCount {get { return MaxSize - _freeSlotCount;}}



		public DynamicPool (int size)
		{
			MaxSize = size;
			_elementBuffer = new T[size];
			_freeSlotIndices = new LinkedElement[size];
			_usedSlotIndices = new LinkedElement[size]; 
			_freeSlotCount = size;
			_lastFreeSlotIndex = MaxSize - 1;
			for(int i=0;i<size;i++) {
				_freeSlotIndices [i] = new LinkedElement ();
				_freeSlotIndices [i].val = i;
				_freeSlotIndices [i].index = i;
				_freeSlotIndices [i].prev = i - 1;
				/*if(_freeSlotIndices[i].prev<0) {
					_freeSlotIndices [i].prev = MaxSize - 1;

				}*/
				_freeSlotIndices [i].next = i + 1;
				/*if(_freeSlotIndices[i].next >= MaxSize) {
					_freeSlotIndices [i].next = 0;
				}*/
				_usedSlotIndices [i] = new LinkedElement ();
				_usedSlotIndices [i].val = i;
			}
		}

		bool initCalled = false;
		public void Init(T[] elements) {
			if(elements.Length<MaxSize) {
				Debug.LogError ("The size of the array in Init() call cannot be less than pool's size");
				return;
			}
			initCalled = true;
			int index = 0;
			foreach(T element in elements) {
				_elementBuffer [index] = elements [index];
				_elementLocationDictionary.Add (element, index);
				index++;
			}
		}


		private LinkedElement GetFreeSlot(int index) {
			return _freeSlotIndices [index];
		}

		private LinkedElement GetUsedSlot(int index) {
			return _usedSlotIndices [index];
		}



		int _returnIndex = -1;
		bool _bFirstIterationWasPassed = false;
		bool _bFirstIterationPassedMultipleTimes = false;
		/// <summary>
		/// This function must be called inside a loop. The loop should end when this function returns null
		/// </summary>
		/// <returns>An item in the pool</returns>
		/// <param name="firstIteration">This should be true when the function is called in the loop's first iteration, otherwise false</param>
		/// <param name="index">This is the index of the returned item in the pool. Can be used to free the item quickly with the index</param>
		public T IterateAndReturnActiveItems(bool firstIteration, out int index, out bool bLastItem) {
			index = -1;
            bLastItem = true;
			if (firstIteration) {
				_returnIndex = _lastUsedSlotIndex;
				if (_bFirstIterationWasPassed) {
					_bFirstIterationPassedMultipleTimes = true;
				}
				_bFirstIterationWasPassed = true;

			} 

			if(!_bFirstIterationWasPassed) {
				Debug.LogError ("This function must be called with firstIteration=true atleast once in a loop. Or the loop didn't terminate when null was returned");
				return default(T);
			}
			if(_bFirstIterationPassedMultipleTimes) {
				Debug.LogError ("The paramter firstIteration must be true only during the first iteration of the function call. Or the loop didn't terminate when null was returned");
				return default(T);
			}

			if(!firstIteration) {
				_returnIndex = _usedSlotIndices [_returnIndex].prev;
			}
			if (_returnIndex >= 0) {
				index = _returnIndex;                
                bLastItem = false;                
				return _elementBuffer [_returnIndex];
			
			} else {
                bLastItem = true;
                _bFirstIterationWasPassed = false;
				_bFirstIterationPassedMultipleTimes = false;
				return default(T);
			}

		}

		/// <summary>
		/// Returns true if any of the pool's objects are being used otherwise false
		/// </summary>
		/// <returns><c>true</c>, if has active elements, <c>false</c> otherwise.</returns>
		public bool bHasActiveElements() {
			if(UsedSlotCount>0) {
				return true;
			}
			return false;
		}


		/*public void AddItem(T item) {
			if (_freeSlotCount > 0) {
				int index = GetFreeSlotIndex ();
				_elementBuffer [index] = item;

				//_freeSlotIndices[_firstFreeSlotIndex].next
				GetFreeSlot (_freeSlotIndices [_firstFreeSlotIndex].next).prev
				= _freeSlotIndices [_firstFreeSlotIndex].prev;
				GetFreeSlot (_freeSlotIndices [_firstFreeSlotIndex].prev).next
				= _freeSlotIndices [_firstFreeSlotIndex].next;
				if (_firstUsedSlotIndex == -1) {
					_firstUsedSlotIndex = _freeSlotIndices [_firstFreeSlotIndex].val;
					_usedSlotIndices [_firstUsedSlotIndex].val = _firstUsedSlotIndex; 
					_usedSlotIndices [_firstUsedSlotIndex].next = -1;
					_usedSlotIndices [_firstUsedSlotIndex].prev = -1;
					_lastUsedSlotIndex = _firstUsedSlotIndex;
				} else {
					int newUsedSlotIndex = _freeSlotIndices [_firstFreeSlotIndex].val;
					_usedSlotIndices [newUsedSlotIndex].val = newUsedSlotIndex;
					_usedSlotIndices [newUsedSlotIndex].next = _usedSlotIndices [_lastUsedSlotIndex].next;
					_usedSlotIndices [newUsedSlotIndex].prev = _lastUsedSlotIndex;
					if(_usedSlotIndices [_lastUsedSlotIndex].next!=-1) {
						_usedSlotIndices [_usedSlotIndices [_lastUsedSlotIndex].next].prev = newUsedSlotIndex;
					}
					_usedSlotIndices [_lastUsedSlotIndex].next = newUsedSlotIndex;
					_lastUsedSlotIndex = newUsedSlotIndex;

				}
				_freeSlotCount--;
				_firstFreeSlotIndex = GetFreeSlot (_freeSlotIndices [_firstFreeSlotIndex].next).index;
			} else {
				Debug.LogError ("No free slots left. Consider increasing the size");
			}
		}*/

		/// <summary>
		/// Adds an item in the next available free slot
		/// </summary>
		/// <param name="index">The index at which the item was added</param>
		/// <param name="item">The item to add</param>
		public void AddItem(out int index, T item) {
			index = -1;
			if (_freeSlotCount > 0) {
				_elementBuffer [_lastFreeSlotIndex] = item;
				index = _lastFreeSlotIndex;
				int lastFreeSlotIndexBack = _lastFreeSlotIndex;
				_lastFreeSlotIndex = _freeSlotIndices [lastFreeSlotIndexBack].prev;


				if (_lastUsedSlotIndex == -1) {
					_lastUsedSlotIndex = lastFreeSlotIndexBack;
				} else {
					//	_freeSlotIndices [_lastFreeSlotIndex].next = -1;
					_usedSlotIndices [_lastUsedSlotIndex].next = lastFreeSlotIndexBack;
					_usedSlotIndices [lastFreeSlotIndexBack].prev = _lastUsedSlotIndex;
					_lastUsedSlotIndex = lastFreeSlotIndexBack;
				}
				_usedSlotIndices [_lastUsedSlotIndex].next = -1;
				_freeSlotCount--;

			} else {
				Debug.LogError ("No more free slots left in the pool. Consider increasing the pool size");
			}
		}


		public void AddItem(T item) {
			int unused;
			AddItem (out unused, item);
		}

        public T GetItemAt(int index)
        {
            return _elementBuffer[index];
        }

		public T GetItem(out int index) {
			index = -1;
			if(!initCalled) {
				Debug.LogError ("GetItem() called before calling Init() ");
			}
			if (_freeSlotCount > 0) {
				T returnItem = _elementBuffer[_lastFreeSlotIndex];//_freeSlotIndices [_lastFreeSlotIndex];
				index = _lastFreeSlotIndex;
				int lastFreeSlotIndexBack = _lastFreeSlotIndex;
				_lastFreeSlotIndex = _freeSlotIndices [lastFreeSlotIndexBack].prev;


				if (_lastUsedSlotIndex == -1) {
					_lastUsedSlotIndex = lastFreeSlotIndexBack;
				} else {
					//	_freeSlotIndices [_lastFreeSlotIndex].next = -1;
					_usedSlotIndices [_lastUsedSlotIndex].next = lastFreeSlotIndexBack;
					_usedSlotIndices [lastFreeSlotIndexBack].prev = _lastUsedSlotIndex;
					_lastUsedSlotIndex = lastFreeSlotIndexBack;
				}
				_usedSlotIndices [_lastUsedSlotIndex].next = -1;
				_freeSlotCount--;
				return returnItem;

			} else {
				Debug.LogError ("No more free slots left in the pool. Consider increasing the pool size");
			}
			return default(T);
		}

		public T GetItem() {			
			int unused;
			return GetItem (out unused);
		}

        public void FreeItem(int index) {
			if(_usedSlotIndices[index].prev!=-1) {
				_usedSlotIndices [_usedSlotIndices [index].prev].next = _usedSlotIndices [index].next;
			}
			if(_usedSlotIndices[index].next!=-1) {
				_usedSlotIndices [_usedSlotIndices [index].next].prev = _usedSlotIndices [index].prev;
			}
			if(index == _lastUsedSlotIndex) {
				_lastUsedSlotIndex = _usedSlotIndices [index].prev;
				if(_lastUsedSlotIndex!=-1) {
					_usedSlotIndices [_lastUsedSlotIndex].next = -1;
				}
			}
			if (_lastFreeSlotIndex == -1) {
				_lastFreeSlotIndex = index;
			} else {
				_freeSlotIndices [_lastFreeSlotIndex].next = index;
				_freeSlotIndices [index].prev = _lastFreeSlotIndex;
				_lastFreeSlotIndex = index;
			}
			_freeSlotIndices [_lastFreeSlotIndex].next = -1;
			_freeSlotCount++;
            if(_freeSlotCount > MaxSize)
            {
                Debug.LogError("free slot count bug entered");
            }
		}
		public bool FreeItem(T element) {
			int index = -1;
			if(!_elementLocationDictionary.TryGetValue (element, out index)) {
			//	Debug.LogError ("Couldn't free the item. Probably the item is not a part of the pool");
				return false;  
			} 
			FreeItem (index);
			return true;
			//Debug.LogError ("freeing>>" + index + ((MonoBehaviour)element).gameObject.name);


		}

        /*public IEnumerator<T> GetEnumerator()
        {
            bool firstIteration = true;
            if (firstIteration)
            {
                _returnIndex = _lastUsedSlotIndex;
                if (_bFirstIterationWasPassed)
                {
                    _bFirstIterationPassedMultipleTimes = true;
                }
                _bFirstIterationWasPassed = true;

            }

           //if (!_bFirstIterationWasPassed)
           // {
           //     Debug.LogError("This function must be called with firstIteration=true atleast once in a loop. Or the loop didn't terminate when null was returned");
           //     yield return default(T);
           // }
           // if (_bFirstIterationPassedMultipleTimes)
           // {
           //     Debug.LogError("The paramter firstIteration must be true only during the first iteration of the function call. Or the loop didn't terminate when null was returned");
           //     yield return default(T);
           // }
            
            if (!firstIteration)
            {
                _returnIndex = _usedSlotIndices[_returnIndex].prev;
            }
            if (_returnIndex >= 0)
            {
                // index = _returnIndex;
                firstIteration = false;
                yield return _elementBuffer[_returnIndex];

            }
            else
            {
                _bFirstIterationWasPassed = false;
                _bFirstIterationPassedMultipleTimes = false;
                yield return default(T);
            }
        }*/

        public IEnumerator<T> GetEnumerator()
        {
            int returnIndex = _lastUsedSlotIndex;
            for(int i=0;i<UsedSlotCount;i++)
            {
                yield return _elementBuffer[returnIndex];
                returnIndex = _usedSlotIndices[returnIndex].prev; 
            }

        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /*public void RemoveItem(T item) {
			int removeIndex = -1;
			_elementLocationDictionary.TryGetValue (item, out removeIndex);
			if(removeIndex == -1) {
				Debug.LogError ("Unable to remove item as it is not present in the buffer. This may not be a pooled item");
				return;
			}
			if(_usedSlotIndices [removeIndex].prev!=-1) {
				_usedSlotIndices [_usedSlotIndices [removeIndex].prev].next = _usedSlotIndices [removeIndex].next;
			}
			if(_usedSlotIndices[removeIndex].next!=-1) {
				_usedSlotIndices [_usedSlotIndices [removeIndex].next].prev = _usedSlotIndices [removeIndex].prev;
			}
		//	_elementBuffer [_usedSlotIndices [removeIndex].val] = default(T);
			_freeSlotIndices [removeIndex].val = removeIndex;
			_freeSlotIndices [removeIndex].next = _freeSlotIndices [_lastFreeSlotIndex].next;
			_freeSlotIndices [removeIndex].prev = _lastFreeSlotIndex;
			_freeSlotIndices [_freeSlotIndices [_lastFreeSlotIndex].next].prev = removeIndex;
			_freeSlotIndices [_lastFreeSlotIndex].next = removeIndex;

			_lastFreeSlotIndex = removeIndex;

			_freeSlotCount++;

		}*/





    }
}

