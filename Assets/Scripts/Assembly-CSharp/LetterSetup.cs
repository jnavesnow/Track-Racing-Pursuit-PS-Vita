using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LetterSetup
{
	public string m_character;

	public bool m_flipped;

	public float m_offset_width;

	public float m_width;

	public float m_height;

	public Vector3[] m_base_vertices;

	public Vector3 m_base_offset;

	public Mesh m_mesh;

	public float m_x_offset;

	public float m_y_offset;

	public bool m_base_offsets_setup;

	public AnimationProgressionVariables m_progression_variables;

	[SerializeField]
	private AnimationStateVariables m_anim_state_vars;

	private LetterAction m_current_letter_action;

	private float m_action_timer;

	private float m_action_delay;

	private float m_action_duration;

	private int finished_action = -1;

	private VertexColour start_colour;

	private VertexColour end_colour;

	private AnimatePerOptions m_last_animate_per;

	public AnimationStateVariables AnimStateVars => m_anim_state_vars;

	public List<ActionLoopCycle> ActiveLoopCycles => m_anim_state_vars.m_active_loop_cycles;

	public bool WaitingToSync => m_anim_state_vars.m_waiting_to_sync;

	public int ActionIndex => m_anim_state_vars.m_action_index;

	public bool InReverse => m_anim_state_vars.m_reverse;

	public int ActionProgress => m_anim_state_vars.m_action_index_progress;

	public bool Active
	{
		get
		{
			return m_anim_state_vars.m_active;
		}
		set
		{
			m_anim_state_vars.m_active = value;
		}
	}

	public LetterSetup(string character, int letter_idx, Mesh mesh, Vector3 base_offset, ref CustomCharacterInfo char_info, int line_num, int word_idx)
	{
		m_character = character;
		m_mesh = mesh;
		m_base_offset = base_offset;
		m_progression_variables = new AnimationProgressionVariables(letter_idx, word_idx, line_num);
		m_anim_state_vars = new AnimationStateVariables();
		m_anim_state_vars.m_active_loop_cycles = new List<ActionLoopCycle>();
		SetupLetterMesh(ref char_info);
		if (m_flipped)
		{
			m_mesh.uv = new Vector2[4]
			{
				mesh.uv[3],
				mesh.uv[2],
				mesh.uv[1],
				mesh.uv[0]
			};
		}
	}

	public void Recycle(string character, int letter_idx, Mesh mesh, Vector3 base_offset, ref CustomCharacterInfo char_info, int line_num, int word_idx)
	{
		m_character = character;
		m_mesh = mesh;
		m_base_offset = base_offset;
		m_progression_variables = new AnimationProgressionVariables(letter_idx, word_idx, line_num);
		SetupLetterMesh(ref char_info);
		if (m_flipped)
		{
			m_mesh.uv = new Vector2[4]
			{
				mesh.uv[3],
				mesh.uv[2],
				mesh.uv[1],
				mesh.uv[0]
			};
		}
		m_current_letter_action = null;
	}

	public void SetupLetterMesh(ref CustomCharacterInfo char_info)
	{
		m_offset_width = char_info.width;
		m_width = char_info.vert.width;
		m_height = char_info.vert.height;
		m_flipped = char_info.flipped;
		m_x_offset = char_info.vert.x;
		m_y_offset = char_info.vert.y;
		if (!m_flipped)
		{
			m_base_vertices = new Vector3[4]
			{
				new Vector3(m_width, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, m_height, 0f),
				new Vector3(m_width, m_height, 0f)
			};
		}
		else
		{
			m_base_vertices = new Vector3[4]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(0f, m_height, 0f),
				new Vector3(m_width, m_height, 0f),
				new Vector3(m_width, 0f, 0f)
			};
		}
	}

	public void SetAnimationVars(LetterSetup master_letter)
	{
		m_anim_state_vars = master_letter.AnimStateVars.Clone();
		m_current_letter_action = null;
		m_anim_state_vars.m_active_loop_cycles = new List<ActionLoopCycle>();
		foreach (ActionLoopCycle active_loop_cycle in master_letter.AnimStateVars.m_active_loop_cycles)
		{
			m_anim_state_vars.m_active_loop_cycles.Add(active_loop_cycle.Clone());
		}
	}

	public void Reset(LetterAnimation animation)
	{
		m_anim_state_vars.Reset();
		if (animation.m_loop_cycles.Count > 0)
		{
			UpdateLoopList(animation);
		}
	}

	public void SetBaseOffset(TextAnchor anchor, TextDisplayAxis display_axis, TextAlignment alignment, List<TextSizeData> text_datas)
	{
		SetupBaseOffsets(anchor, display_axis, alignment, text_datas[m_progression_variables.m_line_value]);
		m_base_offsets_setup = true;
	}

	private void SetupBaseOffsets(TextAnchor anchor, TextDisplayAxis display_axis, TextAlignment alignment, TextSizeData text_data)
	{
		if (display_axis == TextDisplayAxis.HORIZONTAL)
		{
			m_base_offset += new Vector3(m_x_offset, m_y_offset - text_data.m_line_height_offset, 0f);
		}
		else
		{
			m_base_offset += new Vector3(text_data.m_line_height_offset, 0f, 0f);
		}
		m_base_offset.y -= text_data.m_y_max;
		switch (anchor)
		{
		case TextAnchor.MiddleLeft:
		case TextAnchor.MiddleCenter:
		case TextAnchor.MiddleRight:
			m_base_offset.y += text_data.m_total_text_height / 2f;
			break;
		case TextAnchor.LowerLeft:
		case TextAnchor.LowerCenter:
		case TextAnchor.LowerRight:
			m_base_offset.y += text_data.m_total_text_height;
			break;
		}
		float num = 0f;
		if (display_axis == TextDisplayAxis.HORIZONTAL)
		{
			switch (alignment)
			{
			case TextAlignment.Center:
				num = (text_data.m_total_text_width - text_data.m_text_line_width) / 2f;
				break;
			case TextAlignment.Right:
				num = text_data.m_total_text_width - text_data.m_text_line_width;
				break;
			}
		}
		else
		{
			switch (alignment)
			{
			case TextAlignment.Center:
				m_base_offset.y -= (text_data.m_total_text_height - text_data.m_text_line_height) / 2f;
				break;
			case TextAlignment.Right:
				m_base_offset.y -= text_data.m_total_text_height - text_data.m_text_line_height;
				break;
			}
		}
		switch (anchor)
		{
		case TextAnchor.UpperRight:
		case TextAnchor.MiddleRight:
		case TextAnchor.LowerRight:
			m_base_offset.x -= text_data.m_total_text_width - num;
			break;
		case TextAnchor.UpperCenter:
		case TextAnchor.MiddleCenter:
		case TextAnchor.LowerCenter:
			m_base_offset.x -= text_data.m_total_text_width / 2f - num;
			break;
		default:
			m_base_offset.x += num;
			break;
		}
	}

	public void SetMeshState(int action_idx, float action_progress, LetterAnimation animation, AnimatePerOptions animate_per)
	{
		if (action_idx >= 0 && action_idx < animation.m_letter_actions.Count)
		{
			SetupMesh(animation.m_letter_actions[action_idx], Mathf.Clamp(action_progress, 0f, 1f), true, m_progression_variables, animate_per, Mathf.Clamp(action_progress, 0f, 1f));
			return;
		}
		Vector3[] array = new Vector3[4];
		for (int i = 0; i < 4; i++)
		{
			array[i] = m_base_vertices[i] + m_base_offset;
		}
		m_mesh.vertices = array;
		m_mesh.colors = new Color[4]
		{
			Color.white,
			Color.white,
			Color.white,
			Color.white
		};
	}

	private void SetNextActionIndex(LetterAnimation animation)
	{
		m_anim_state_vars.m_action_index_progress++;
		int num = 0;
		while (num < m_anim_state_vars.m_active_loop_cycles.Count)
		{
			ActionLoopCycle actionLoopCycle = m_anim_state_vars.m_active_loop_cycles[num];
			if ((actionLoopCycle.m_loop_type != LOOP_TYPE.LOOP || m_anim_state_vars.m_action_index != actionLoopCycle.m_end_action_idx) && (actionLoopCycle.m_loop_type != LOOP_TYPE.LOOP_REVERSE || ((!m_anim_state_vars.m_reverse || m_anim_state_vars.m_action_index != actionLoopCycle.m_start_action_idx) && (m_anim_state_vars.m_reverse || m_anim_state_vars.m_action_index != actionLoopCycle.m_end_action_idx))))
			{
				break;
			}
			int num2;
			if (actionLoopCycle.m_loop_type != LOOP_TYPE.LOOP)
			{
				num2 = (m_anim_state_vars.m_reverse ? 1 : 0);
				if (num2 == 0)
				{
					goto IL_00c0;
				}
			}
			else
			{
				num2 = 1;
			}
			actionLoopCycle.m_number_of_loops--;
			goto IL_00c0;
			IL_00c0:
			if (actionLoopCycle.m_loop_type == LOOP_TYPE.LOOP_REVERSE)
			{
				m_anim_state_vars.m_reverse = !m_anim_state_vars.m_reverse;
			}
			actionLoopCycle.FirstPass = false;
			if (num2 != 0 && actionLoopCycle.m_number_of_loops == 0)
			{
				m_anim_state_vars.m_active_loop_cycles.RemoveAt(num);
				num--;
				if (actionLoopCycle.m_loop_type == LOOP_TYPE.LOOP_REVERSE)
				{
					m_anim_state_vars.m_action_index = actionLoopCycle.m_end_action_idx;
				}
				num++;
				continue;
			}
			if (actionLoopCycle.m_number_of_loops < 0)
			{
				actionLoopCycle.m_number_of_loops = -1;
			}
			if (actionLoopCycle.m_loop_type == LOOP_TYPE.LOOP)
			{
				m_anim_state_vars.m_action_index = actionLoopCycle.m_start_action_idx;
			}
			return;
		}
		m_anim_state_vars.m_action_index += ((!m_anim_state_vars.m_reverse) ? 1 : (-1));
		if (m_anim_state_vars.m_action_index >= animation.m_letter_actions.Count)
		{
			m_anim_state_vars.m_active = false;
			m_anim_state_vars.m_action_index = animation.m_letter_actions.Count - 1;
		}
	}

	private void UpdateLoopList(LetterAnimation animation)
	{
		foreach (ActionLoopCycle loop_cycle in animation.m_loop_cycles)
		{
			if (loop_cycle.m_start_action_idx != m_anim_state_vars.m_action_index)
			{
				continue;
			}
			int spanWidth = loop_cycle.SpanWidth;
			int num = 0;
			foreach (ActionLoopCycle active_loop_cycle in m_anim_state_vars.m_active_loop_cycles)
			{
				if (loop_cycle.m_start_action_idx == active_loop_cycle.m_start_action_idx && loop_cycle.m_end_action_idx == active_loop_cycle.m_end_action_idx)
				{
					num = -1;
					break;
				}
				if (spanWidth < active_loop_cycle.SpanWidth)
				{
					break;
				}
				num++;
			}
			if (num >= 0)
			{
				m_anim_state_vars.m_active_loop_cycles.Insert(num, loop_cycle.Clone());
			}
		}
	}

	public void ContinueAction(float animation_timer, LetterAnimation animation, AnimatePerOptions animate_per)
	{
		if (!m_anim_state_vars.m_waiting_to_sync)
		{
			return;
		}
		m_anim_state_vars.m_break_delay = 0f;
		m_anim_state_vars.m_waiting_to_sync = false;
		m_anim_state_vars.m_timer_offset = animation_timer;
		int action_index = m_anim_state_vars.m_action_index;
		SetNextActionIndex(animation);
		if (m_anim_state_vars.m_active)
		{
			if (!m_anim_state_vars.m_reverse && m_anim_state_vars.m_action_index_progress > m_anim_state_vars.m_action_index)
			{
				animation.m_letter_actions[m_anim_state_vars.m_action_index].SoftReset(animation.m_letter_actions[action_index], m_progression_variables, animate_per);
			}
			if (action_index != m_anim_state_vars.m_action_index)
			{
				UpdateLoopList(animation);
			}
		}
	}

	private void SetCurrentLetterAction(LetterAction letter_action)
	{
		m_current_letter_action = letter_action;
		m_action_delay = Mathf.Max(m_current_letter_action.m_delay_progression.GetValue(m_progression_variables, m_last_animate_per), 0f);
		m_action_duration = Mathf.Max(m_current_letter_action.m_duration_progression.GetValue(m_progression_variables, m_last_animate_per), 0f);
		if (m_anim_state_vars.m_active_loop_cycles != null && m_anim_state_vars.m_active_loop_cycles.Count > 0 && m_anim_state_vars.m_active_loop_cycles[0].m_delay_first_only && !m_anim_state_vars.m_active_loop_cycles[0].FirstPass && m_current_letter_action.m_delay_progression.m_progression != ValueProgression.Constant && (m_anim_state_vars.m_reverse || !m_current_letter_action.m_force_same_start_time))
		{
			m_action_delay = 0f;
		}
	}

	public LETTER_ANIMATION_STATE AnimateMesh(bool force_render, float timer, TextAnchor text_anchor, int lowest_action_progress, LetterAnimation animation, AnimatePerOptions animate_per, float delta_time, EffectManager effect_manager)
	{
		m_last_animate_per = animate_per;
		if (animation.m_letter_actions.Count > 0 && m_anim_state_vars.m_action_index < animation.m_letter_actions.Count)
		{
			if (!m_anim_state_vars.m_active && !force_render)
			{
				return LETTER_ANIMATION_STATE.STOPPED;
			}
			bool flag = false;
			if (m_anim_state_vars.m_action_index != m_anim_state_vars.m_prev_action_index)
			{
				SetCurrentLetterAction(animation.m_letter_actions[m_anim_state_vars.m_action_index]);
				flag = true;
				m_anim_state_vars.m_started_action = false;
			}
			else if (m_current_letter_action == null)
			{
				SetCurrentLetterAction(animation.m_letter_actions[m_anim_state_vars.m_action_index]);
			}
			m_anim_state_vars.m_prev_action_index = m_anim_state_vars.m_action_index;
			if (force_render)
			{
				SetupMesh(m_current_letter_action, m_anim_state_vars.m_action_progress, true, m_progression_variables, animate_per, m_anim_state_vars.m_linear_progress);
			}
			if (m_anim_state_vars.m_waiting_to_sync)
			{
				if (m_current_letter_action.m_action_type == ACTION_TYPE.BREAK)
				{
					if (!force_render && m_anim_state_vars.m_break_delay > 0f)
					{
						m_anim_state_vars.m_break_delay -= delta_time;
						if (m_anim_state_vars.m_break_delay <= 0f)
						{
							ContinueAction(timer, animation, animate_per);
							return LETTER_ANIMATION_STATE.PLAYING;
						}
					}
					return LETTER_ANIMATION_STATE.WAITING;
				}
				if (lowest_action_progress < m_anim_state_vars.m_action_index_progress)
				{
					return LETTER_ANIMATION_STATE.PLAYING;
				}
				if (!force_render)
				{
					m_anim_state_vars.m_waiting_to_sync = false;
					m_anim_state_vars.m_timer_offset = timer;
				}
			}
			else if (!force_render && (m_current_letter_action.m_action_type == ACTION_TYPE.BREAK || (!m_anim_state_vars.m_reverse && m_current_letter_action.m_force_same_start_time && lowest_action_progress < m_anim_state_vars.m_action_index_progress)))
			{
				m_anim_state_vars.m_waiting_to_sync = true;
				m_anim_state_vars.m_break_delay = Mathf.Max(m_current_letter_action.m_duration_progression.GetValue(m_progression_variables, animate_per), 0f);
				return LETTER_ANIMATION_STATE.PLAYING;
			}
			if (force_render)
			{
				if (m_anim_state_vars.m_active)
				{
					return LETTER_ANIMATION_STATE.PLAYING;
				}
				return LETTER_ANIMATION_STATE.STOPPED;
			}
			finished_action = -1;
			m_anim_state_vars.m_action_progress = 0f;
			m_anim_state_vars.m_linear_progress = 0f;
			m_action_timer = timer - m_anim_state_vars.m_timer_offset;
			if (m_anim_state_vars.m_reverse || m_action_timer > m_action_delay)
			{
				m_anim_state_vars.m_linear_progress = (m_action_timer - ((!m_anim_state_vars.m_reverse) ? m_action_delay : 0f)) / m_action_duration;
				if (m_anim_state_vars.m_reverse)
				{
					if (m_action_timer >= m_action_duration)
					{
						m_anim_state_vars.m_linear_progress = 0f;
					}
					else
					{
						m_anim_state_vars.m_linear_progress = 1f - m_anim_state_vars.m_linear_progress;
					}
				}
				if (!m_anim_state_vars.m_started_action)
				{
					if (m_current_letter_action.m_audio_on_start != null && (m_progression_variables.m_letter_value == 0 || !m_current_letter_action.m_starting_in_sync || m_current_letter_action.m_audio_on_start_delay.m_progression != ValueProgression.Constant))
					{
						effect_manager.PlayAudioClip(m_current_letter_action.m_audio_on_start, m_current_letter_action.m_audio_on_start_delay.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_start_offset.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_start_volume.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_start_pitch.GetValue(m_progression_variables, animate_per));
					}
					m_anim_state_vars.m_started_action = true;
				}
				m_anim_state_vars.m_action_progress = EasingManager.GetEaseProgress(m_current_letter_action.m_ease_type, m_anim_state_vars.m_linear_progress);
				if ((!m_anim_state_vars.m_reverse && m_anim_state_vars.m_linear_progress >= 1f) || (m_anim_state_vars.m_reverse && m_action_timer >= m_action_duration + m_action_delay))
				{
					m_anim_state_vars.m_action_progress = ((!m_anim_state_vars.m_reverse) ? 1 : 0);
					m_anim_state_vars.m_linear_progress = ((!m_anim_state_vars.m_reverse) ? 1 : 0);
					if (!m_anim_state_vars.m_reverse)
					{
						finished_action = m_anim_state_vars.m_action_index;
					}
					int action_index = m_anim_state_vars.m_action_index;
					float action_delay = m_action_delay;
					SetNextActionIndex(animation);
					if (m_anim_state_vars.m_active)
					{
						if (!m_anim_state_vars.m_reverse)
						{
							m_anim_state_vars.m_started_action = false;
						}
						if (!m_anim_state_vars.m_reverse && m_anim_state_vars.m_action_index_progress > m_anim_state_vars.m_action_index)
						{
							animation.m_letter_actions[m_anim_state_vars.m_action_index].SoftReset(animation.m_letter_actions[action_index], m_progression_variables, animate_per, m_anim_state_vars.m_action_index == 0);
						}
						else if (m_anim_state_vars.m_reverse)
						{
							animation.m_letter_actions[m_anim_state_vars.m_action_index].SoftResetStarts(animation.m_letter_actions[action_index], m_progression_variables, animate_per);
						}
						m_anim_state_vars.m_timer_offset += action_delay + m_action_duration;
						if (action_index != m_anim_state_vars.m_action_index)
						{
							UpdateLoopList(animation);
						}
						else
						{
							SetCurrentLetterAction(animation.m_letter_actions[m_anim_state_vars.m_action_index]);
						}
					}
				}
			}
			SetupMesh(m_current_letter_action, m_anim_state_vars.m_action_progress, force_render || flag, m_progression_variables, animate_per, m_anim_state_vars.m_linear_progress);
			if (finished_action > -1 && m_current_letter_action.m_audio_on_finish != null && (m_progression_variables.m_letter_value == 0 || !m_current_letter_action.m_starting_in_sync))
			{
				effect_manager.PlayAudioClip(m_current_letter_action.m_audio_on_finish, m_current_letter_action.m_audio_on_finish_delay.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_finish_offset.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_finish_volume.GetValue(m_progression_variables, animate_per), m_current_letter_action.m_audio_on_finish_pitch.GetValue(m_progression_variables, animate_per));
			}
		}
		else
		{
			Vector3[] array = new Vector3[4];
			for (int i = 0; i < 4; i++)
			{
				array[i] = m_base_vertices[i] + m_base_offset;
			}
			m_mesh.vertices = array;
			m_anim_state_vars.m_active = false;
		}
		if (m_anim_state_vars.m_active)
		{
			return LETTER_ANIMATION_STATE.PLAYING;
		}
		return LETTER_ANIMATION_STATE.STOPPED;
	}

	private void SetupMesh(LetterAction letter_action, float action_progress, bool first_action_call, AnimationProgressionVariables progression_variables, AnimatePerOptions animate_per, float linear_progress)
	{
		if (first_action_call || !letter_action.StaticPosition || !letter_action.StaticRotation || !letter_action.StaticScale)
		{
			Vector3[] array = new Vector3[4];
			for (int i = 0; i < 4; i++)
			{
				Vector3 zero = Vector3.zero;
				if (letter_action.m_letter_anchor == TextAnchor.UpperRight || letter_action.m_letter_anchor == TextAnchor.MiddleRight || letter_action.m_letter_anchor == TextAnchor.LowerRight)
				{
					zero += new Vector3(m_width, 0f, 0f);
				}
				else if (letter_action.m_letter_anchor == TextAnchor.UpperCenter || letter_action.m_letter_anchor == TextAnchor.MiddleCenter || letter_action.m_letter_anchor == TextAnchor.LowerCenter)
				{
					zero += new Vector3(m_width / 2f, 0f, 0f);
				}
				if (letter_action.m_letter_anchor == TextAnchor.MiddleLeft || letter_action.m_letter_anchor == TextAnchor.MiddleCenter || letter_action.m_letter_anchor == TextAnchor.MiddleRight)
				{
					zero += new Vector3(0f, m_height / 2f, 0f);
				}
				else if (letter_action.m_letter_anchor == TextAnchor.LowerLeft || letter_action.m_letter_anchor == TextAnchor.LowerCenter || letter_action.m_letter_anchor == TextAnchor.LowerRight)
				{
					zero += new Vector3(0f, m_height, 0f);
				}
				array[i] = m_base_vertices[i];
				array[i] -= zero;
				Vector3 value = letter_action.m_start_scale.GetValue(progression_variables, animate_per);
				Vector3 value2 = letter_action.m_end_scale.GetValue(progression_variables, animate_per);
				if (letter_action.m_scale_axis_ease_data.m_override_default)
				{
					array[i] = Vector3.Scale(array[i], new Vector3(EffectManager.FloatLerp(value.x, value2.x, EasingManager.GetEaseProgress(letter_action.m_scale_axis_ease_data.m_x_ease, linear_progress)), EffectManager.FloatLerp(value.y, value2.y, EasingManager.GetEaseProgress(letter_action.m_scale_axis_ease_data.m_y_ease, linear_progress)), EffectManager.FloatLerp(value.z, value2.z, EasingManager.GetEaseProgress(letter_action.m_scale_axis_ease_data.m_z_ease, linear_progress))));
				}
				else
				{
					array[i] = Vector3.Scale(array[i], EffectManager.Vector3Lerp(value, value2, action_progress));
				}
				Vector3 value3 = letter_action.m_start_euler_rotation.GetValue(progression_variables, animate_per);
				Vector3 value4 = letter_action.m_end_euler_rotation.GetValue(progression_variables, animate_per);
				if (letter_action.m_rotation_axis_ease_data.m_override_default)
				{
					array[i] = Quaternion.Euler(EffectManager.FloatLerp(value3.x, value4.x, EasingManager.GetEaseProgress(letter_action.m_rotation_axis_ease_data.m_x_ease, linear_progress)), EffectManager.FloatLerp(value3.y, value4.y, EasingManager.GetEaseProgress(letter_action.m_rotation_axis_ease_data.m_y_ease, linear_progress)), EffectManager.FloatLerp(value3.z, value4.z, EasingManager.GetEaseProgress(letter_action.m_rotation_axis_ease_data.m_z_ease, linear_progress))) * array[i];
				}
				else
				{
					array[i] = Quaternion.Euler(EffectManager.Vector3Lerp(value3, value4, action_progress)) * array[i];
				}
				array[i] += zero;
				Vector3 from_vec = (letter_action.m_start_pos.m_force_position_override ? Vector3.zero : m_base_offset) + letter_action.m_start_pos.GetValue(progression_variables, animate_per);
				Vector3 to_vec = (letter_action.m_end_pos.m_force_position_override ? Vector3.zero : m_base_offset) + letter_action.m_end_pos.GetValue(progression_variables, animate_per);
				if (letter_action.m_position_axis_ease_data.m_override_default)
				{
					array[i] += new Vector3(EffectManager.FloatLerp(from_vec.x, to_vec.x, EasingManager.GetEaseProgress(letter_action.m_position_axis_ease_data.m_x_ease, linear_progress)), EffectManager.FloatLerp(from_vec.y, to_vec.y, EasingManager.GetEaseProgress(letter_action.m_position_axis_ease_data.m_y_ease, linear_progress)), EffectManager.FloatLerp(from_vec.z, to_vec.z, EasingManager.GetEaseProgress(letter_action.m_position_axis_ease_data.m_z_ease, linear_progress)));
				}
				else
				{
					array[i] += EffectManager.Vector3Lerp(from_vec, to_vec, action_progress);
				}
			}
			m_mesh.vertices = array;
		}
		if (first_action_call || !letter_action.StaticColour)
		{
			if (letter_action.m_use_gradient_start || letter_action.m_use_gradient)
			{
				start_colour = letter_action.m_start_vertex_colour.GetValue(progression_variables, animate_per);
			}
			else
			{
				start_colour = new VertexColour(letter_action.m_start_colour.GetValue(progression_variables, animate_per));
			}
			if (letter_action.m_use_gradient_end || letter_action.m_use_gradient)
			{
				end_colour = letter_action.m_end_vertex_colour.GetValue(progression_variables, animate_per);
			}
			else
			{
				end_colour = new VertexColour(letter_action.m_end_colour.GetValue(progression_variables, animate_per));
			}
			if (!m_flipped)
			{
				m_mesh.colors = new Color[4]
				{
					Color.Lerp(start_colour.top_right, end_colour.top_right, action_progress),
					Color.Lerp(start_colour.top_left, end_colour.top_left, action_progress),
					Color.Lerp(start_colour.bottom_left, end_colour.bottom_left, action_progress),
					Color.Lerp(start_colour.bottom_right, end_colour.bottom_right, action_progress)
				};
			}
			else
			{
				m_mesh.colors = new Color[4]
				{
					Color.Lerp(start_colour.top_left, end_colour.top_left, action_progress),
					Color.Lerp(start_colour.bottom_left, end_colour.bottom_left, action_progress),
					Color.Lerp(start_colour.bottom_right, end_colour.bottom_right, action_progress),
					Color.Lerp(start_colour.top_right, end_colour.top_right, action_progress)
				};
			}
		}
	}
}

