import streamlit as st
import requests

API_BASE = st.secrets.get("api_base") or "http://localhost:7071/api"

st.set_page_config(page_title="Gerenciador de Catálogos Netflix", layout="wide")
st.title("🎬 Gerenciador de Catálogos Netflix")

with st.expander("Cadastrar novo catálogo"):
    with st.form("novo_catalogo"):
        titulo = st.text_input("Título")
        genero = st.text_input("Gênero")
        ano = st.number_input("Ano", min_value=1900, max_value=2100, value=2024)
        classificacao = st.number_input("Classificação", min_value=0, max_value=18, value=0)
        disponivel = st.checkbox("Disponível", value=True)
        capa = st.file_uploader("Capa", type=["jpg", "png"])
        submitted = st.form_submit_button("Salvar")

        if submitted:
            url_capa = None
            if capa:
                files = {"file": (capa.name, capa.getvalue(), capa.type)}
                r = requests.post(f"{API_BASE}/catalogos/capa", files=files)
                if r.ok:
                    url_capa = r.json().get("url")
                else:
                    st.error("Erro ao fazer upload da capa.")
            payload = {
                "titulo": titulo,
                "genero": genero,
                "ano": int(ano),
                "classificacao": int(classificacao),
                "disponivel": disponivel,
                "urlCapa": url_capa
            }
            r = requests.post(f"{API_BASE}/catalogos", json=payload)
            if r.status_code in (200,201):
                st.success("Catálogo cadastrado com sucesso.")
            else:
                st.error(f"Erro: {r.text}")

st.write("---")

# Busca / Listagem
st.subheader("Catálogos")
col1, col2 = st.columns([2,1])
with col1:
    genero_filter = st.text_input("Filtrar por gênero")
    ano_filter = st.text_input("Filtrar por ano (deixe vazio para ignorar)")
    if st.button("Aplicar filtro"):
        params = {}
        if genero_filter:
            params["genero"] = genero_filter
        if ano_filter.isnumeric():
            params["ano"] = ano_filter
        r = requests.get(f"{API_BASE}/catalogos/filtro", params=params)
        if r.ok:
            items = r.json()
        else:
            st.error("Erro ao buscar")
            items = []
    else:
        r = requests.get(f"{API_BASE}/catalogos")
        items = r.json() if r.ok else []

    for it in items:
        st.markdown(f"**{it.get('titulo')}**  — {it.get('genero')} ({it.get('ano')})")
        if it.get('urlCapa'):
            st.image(it.get('urlCapa'), width=150)
        st.write(f"Classificação: {it.get('classificacao')} • Disponível: {it.get('disponivel')}")
        with st.expander("Editar / Excluir"):
            with st.form(f"form_edit_{it.get('id')}"):
                t = st.text_input("Título", value=it.get('titulo'))
                g = st.text_input("Gênero", value=it.get('genero'))
                a = st.number_input("Ano", value=it.get('ano') or 2000)
                c = st.number_input("Classificação", value=it.get('classificacao') or 0)
                d = st.checkbox("Disponível", value=it.get('disponivel'))
                submit_edit = st.form_submit_button("Salvar Alterações")
                if submit_edit:
                    payload = {"titulo": t, "genero": g, "ano": int(a), "classificacao": int(c), "disponivel": d, "urlCapa": it.get('urlCapa')}
                    r = requests.put(f"{API_BASE}/catalogos/{it.get('id')}", json=payload)
                    if r.ok:
                        st.success("Atualizado")
                    else:
                        st.error("Erro ao atualizar")
            if st.button(f"Excluir {it.get('id')}"):
                r = requests.delete(f"{API_BASE}/catalogos/{it.get('id')}")
                if r.ok:
                    st.success("Excluído")
                else:
                    st.error("Erro ao excluir")
with col2:
    st.info("API Base: " + API_BASE)
