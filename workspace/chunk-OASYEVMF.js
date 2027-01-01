import{E as mi,P as vn,Q as pi,R as Ha,S as gi,T as hi,U as et,V as qa,W as ja,X as xr,Y as Va,c as ui,e as ce,g as Ue,h as fi,j as Oa,jb as Ka,q as Gt,r as nn,s as Ft,t as di,u as Ma,v as Cr,w as Wa,x as Na,y as za}from"./chunk-O3GJOQMC.js";import{$ as Ji,$c as st,$l as d,Ag as ya,Ak as vr,Al as Dt,Db as sa,Ek as H,F as Xi,Fb as ti,Fj as W,G as Qi,Gb as la,Gk as E,Ha as qt,Hg as Qe,Hk as Ne,Ik as Sr,Il as Ir,Im as Er,Jg as $a,Ji as Xt,Jk as k,K as De,Kb as O,Kf as ga,Kl as R,Lb as ca,Li as ba,Lj as oi,Ll as ie,Lm as J,M as Ge,Ma as ia,Mb as ni,Mj as Ea,Ml as I,Na as aa,Nl as La,Oa as oa,Ob as ua,Of as ha,Oi as Aa,Pi as wa,Pk as B,Qa as _r,Qk as L,R as V,Ra as ve,Rb as fa,Ri as ii,S as Fe,Sb as An,Sk as q,T as A,Ta as Se,Tb as T,Ti as lt,Tk as Ra,Tl as Da,U as j,Ua as jt,Ub as F,Uc as da,Ui as Bt,Ul as ut,Vb as ri,Vf as vt,Vj as Qt,Vk as Je,Wb as re,Wi as va,Wk as ci,Wl as Ae,Xa as Vt,Xi as Sa,Xk as wn,Xl as Ga,Yc as Kt,Yf as St,Yj as Ca,Yl as xe,Z as Zi,Zi as Ia,_ as $n,_c as N,_i as Lt,_k as Jt,_l as le,ac as Me,ag as It,ai as Ar,c as y,ca as Z,cd as v,cl as en,cm as Fa,d as Ki,dd as br,df as Te,dg as _a,dm as b,ea,ec as be,ek as si,el as tn,em as K,fa as ne,fc as oe,fd as ma,g as pr,gl as se,ha as Oe,hg as Et,hm as s,ia as at,ig as Ct,ik as xa,im as $,j as ge,jc as ot,jg as xt,jk as Ua,jl as Ta,ka as hr,kd as We,kk as ke,kl as ze,lk as li,mg as Ut,mk as Pa,na as ta,nk as Ze,o as gr,ob as yr,of as Yt,og as Pt,pb as bn,pd as Ie,pf as pa,pg as Rt,pj as ai,q as Yi,qa as Q,qb as $e,qm as _,ra as he,rl as fe,s as At,sg as Tt,sl as de,t as Ht,tb as ae,tg as kt,tk as ct,tl as me,va as na,vk as Zt,wk as Ee,x as wt,xa as ra,xc as $r,xk as wr,xl as pe,yi as te,yl as ka,z as ei,zk as Ce,zl as Ba}from"./chunk-3XQ2Q7XM.js";var vi=null,Ot=new Map;async function Qa(){vi=await import("./callbacks-ORB6BCXD.js")}var ks=new Map;function Mt(n,e,t){if(!(n instanceof Uint8Array)||e<0||t<0||e>n.byteLength-t)throw new RangeError("Invalid buffer range");return new Uint8Array(n.buffer,n.byteOffset+e,t)}function Za(n){let e=globalThis.__awauiCanvases,t=e&&typeof e.get=="function"?e.get(n):null;return t||(typeof document<"u"&&typeof document.querySelector=="function"?document.querySelector(`canvas[data-awaui-handle="${n}"]`):null)}function Ja(n,e,t,r,i,a,o=null,l=null,c=!1){let f=Ot.get(n);if(f)return f.lost?0:1;let u=Za(n);if(!u||typeof u.getContext!="function")return 0;let m=null;try{m=u.getContext("webgl2",{alpha:!!r,premultipliedAlpha:!0,antialias:!!i,depth:!1,stencil:!1,preserveDrawingBuffer:!!a,failIfMajorPerformanceCaveat:c,powerPreference:"high-performance"})}catch{m=null}if(!m)return 0;let g=new AbortController,p={handle:n,canvas:u,gl:m,abort:g,lost:!1,fullLoc:null,solidLoc:null,variants:[],loc:null,vao:null,vaoConfigured:!1,perspectiveProgram:null,perspectiveVao:null,perspectiveLoc:null,pVaoConfigured:!1,triangleProgram:null,triangleVao:null,triangleLoc:null,tVaoConfigured:!1,activePipeline:0,blendMode:-1,unpackAligned:!1,lastUniformTarget:new Float32Array(4),hasUniformTarget:!1,lastUniformDst:new Float32Array(4),hasUniformDst:!1,boundTex:[-1,-1,-1,-1,-1],maskFallback:null,layerFallback:null,quadBits:0,activeTexSlot:-1,boundBuffer:null,boundOffset:-1,boundAttribPipeline:-1,textures:new Map,buffers:new Map,vboPool:[],vboUsed:0,instance:null,clipTexture:null,clipCapacity:0,passHeight:0,passTarget:0,targetWidth:0,targetHeight:0};return oo(p,e,t,o,l)?(Bs(p),Ot.set(n,p),1):0}function eo(n){let e=Ot.get(n);return!e||e.lost?0:e.gl.getParameter(e.gl.MAX_TEXTURE_SIZE)|0}function to(n){let e=Ot.get(n);if(e){Ot.delete(n);try{e.abort.abort()}catch{}for(let t of e.textures.values())so(e,t);e.textures.clear(),Si(e,!0),e.clipTexture&&(e.gl.deleteTexture(e.clipTexture),e.clipTexture=null,e.clipCapacity=0),e.maskFallback&&e.gl.deleteTexture(e.maskFallback),e.layerFallback&&e.gl.deleteTexture(e.layerFallback),e.fullLoc&&e.gl.deleteProgram(e.fullLoc.program),e.solidLoc&&e.gl.deleteProgram(e.solidLoc.program);for(let t of e.variants)t&&e.gl.deleteProgram(t.program);e.vao&&(e.gl.deleteVertexArray(e.vao),e.vao=null),e.perspectiveProgram&&(e.gl.deleteProgram(e.perspectiveProgram),e.perspectiveProgram=null),e.perspectiveVao&&(e.gl.deleteVertexArray(e.perspectiveVao),e.perspectiveVao=null),e.triangleProgram&&(e.gl.deleteProgram(e.triangleProgram),e.triangleProgram=null),e.triangleVao&&(e.gl.deleteVertexArray(e.triangleVao),e.triangleVao=null)}}function no(n,e,t){let r=Ot.get(n);return!r||r.lost||!e||!t?0:(r.sources&&(r.sources.tVertex=e,r.sources.tFragment=t),ro(r,e,t)?1:0)}function ro(n,e,t){let r=n.gl,i=Sn(r,e,t);return i?(n.triangleProgram=i,n.triangleVao=r.createVertexArray(),n.tVaoConfigured=!1,r.useProgram(i),n.triangleLoc={target:r.getUniformLocation(i,"u_target"),dst:r.getUniformLocation(i,"u_dst"),targetSize:r.getUniformLocation(i,"u_targetSize"),flipY:r.getUniformLocation(i,"u_flipY")},r.uniform1i(r.getUniformLocation(i,"u_lut"),1),r.uniform1i(r.getUniformLocation(i,"u_clip"),2),r.uniform1i(r.getUniformLocation(i,"u_dstTex"),3),r.uniform1i(r.getUniformLocation(i,"u_clips"),4),n.loc&&r.useProgram(n.loc.program),!0):!1}function Bs(n){let e=n.abort.signal;n.canvas.addEventListener("webglcontextlost",t=>{t.preventDefault(),io(n)},{signal:e}),n.canvas.addEventListener("webglcontextrestored",()=>{Ls(n)},{signal:e})}function io(n){if(!n.lost){n.lost=!0,n.textures.clear(),Si(n,!1),n.clipTexture=null,n.clipCapacity=0,n.maskFallback=n.layerFallback=null,n.fullLoc=n.solidLoc=n.loc=null,n.variants.length=0,n.vao=null,n.vaoConfigured=!1,n.perspectiveProgram=null,n.perspectiveVao=null,n.pVaoConfigured=!1,n.perspectiveLoc=null,n.triangleProgram=null,n.triangleVao=null,n.tVaoConfigured=!1,n.triangleLoc=null,n.blendMode=-1,n.unpackAligned=!1,n.boundTex.fill(-1),n.activeTexSlot=-1;try{vi?.OnContextLost(n.handle)}catch{}}}function Ls(n){n.lost=!1;let e=n.canvas.getContext("webgl2");if(e){if(n.gl=e,n.textures.clear(),Si(n,!1),n.maskFallback=n.layerFallback=null,n.fullLoc=n.solidLoc=n.loc=null,n.variants.length=0,n.vao=null,n.vaoConfigured=!1,n.perspectiveProgram=null,n.perspectiveVao=null,n.pVaoConfigured=!1,n.triangleProgram=null,n.triangleVao=null,n.tVaoConfigured=!1,n.triangleLoc=null,n.blendMode=-1,n.unpackAligned=!1,n.boundTex.fill(-1),n.activeTexSlot=-1,n.sources&&!oo(n,n.sources.vertex,n.sources.fragment,n.sources.pVertex,n.sources.pFragment)){n.lost=!0;return}n.sources?.tVertex&&n.sources?.tFragment&&ro(n,n.sources.tVertex,n.sources.tFragment);try{vi?.OnContextRestored(n.handle)}catch{}}}function Ya(n,e,t){let r=n.createShader(e);return n.shaderSource(r,t),n.compileShader(r),n.getShaderParameter(r,n.COMPILE_STATUS)?r:(console.error("AwAUI WebGL shader compile failed: "+n.getShaderInfoLog(r)),n.deleteShader(r),null)}function Sn(n,e,t){let r=Ya(n,n.VERTEX_SHADER,e),i=Ya(n,n.FRAGMENT_SHADER,t);if(!r||!i)return r&&n.deleteShader(r),i&&n.deleteShader(i),null;let a=n.createProgram();return n.attachShader(a,r),n.attachShader(a,i),n.linkProgram(a),n.deleteShader(r),n.deleteShader(i),n.getProgramParameter(a,n.LINK_STATUS)?a:(console.error("AwAUI WebGL program link failed: "+n.getProgramInfoLog(a)),n.deleteProgram(a),null)}function $i(n,e){n.useProgram(e);let t={program:e,coverage:n.getUniformLocation(e,"u_coverage"),layer:n.getUniformLocation(e,"u_layer"),clip:n.getUniformLocation(e,"u_clip"),samplers:-1,target:n.getUniformLocation(e,"u_target"),dst:n.getUniformLocation(e,"u_dst"),targetSize:n.getUniformLocation(e,"u_targetSize"),flipY:n.getUniformLocation(e,"u_flipY")};return n.uniform1i(t.coverage,0),n.uniform1i(n.getUniformLocation(e,"u_lut"),1),n.uniform1i(t.clip,2),n.uniform1i(n.getUniformLocation(e,"u_dstTex"),3),n.uniform1i(n.getUniformLocation(e,"u_clips"),4),t}function _i(n,e){let t=n.gl;n.loc=e,t.useProgram(e.program),t.bindVertexArray(n.vao),e.targetSize&&t.uniform2f(e.targetSize,n.targetWidth,n.targetHeight),e.flipY&&t.uniform1f(e.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&e.target&&t.uniform4f(e.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&e.dst&&t.uniform4f(e.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3])}var bi=5,ao=6,Ai=1,wi=2,Ur=4;function Xa(n,e,t){let r=n.createTexture();return n.activeTexture(n.TEXTURE0+e),n.bindTexture(n.TEXTURE_2D,r),n.texStorage2D(n.TEXTURE_2D,1,t,3,3),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_MIN_FILTER,n.NEAREST),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_MAG_FILTER,n.NEAREST),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_S,n.CLAMP_TO_EDGE),n.texParameteri(n.TEXTURE_2D,n.TEXTURE_WRAP_T,n.CLAMP_TO_EDGE),r}function Ds(n,e,t){let r=e.samplers<0?-1:e.samplers^t;r&Ai&&n.uniform1i(e.coverage,t&Ai?0:bi),r&wi&&n.uniform1i(e.layer,t&wi?0:ao),r&Ur&&n.uniform1i(e.clip,t&Ur?2:bi),e.samplers=t}function Gs(n,e,t,r){let i=t+r*176;if(!e||t<0||i>e.byteLength)return n.fullLoc;let a=1,o=0;for(let l=t+160;l<i;l+=176){let c=e.getUint32(l,!0);if(c===3&&(o|=Ai),c===4&&(o|=wi),!(o&Ur)&&e.getFloat32(l-24,!0)!==0&&(o|=Ur),c>6)return c===7&&r===1&&e.getUint32(l+8,!0)<=8?yi(n,4):n.fullLoc;let f=e.getUint32(l+4,!0)&15,u=e.getUint32(l+12,!0);if(!(f===0&&u===0)){if(f>5||u>27)return n.fullLoc;if(u===2&&r===1&&c===4)return yi(n,5);u!==0?a=3:f!==5&&a!==3?a=6:a===1&&(a=2)}}return n.quadBits=o,a===1?n.solidLoc:yi(n,a)}function yi(n,e){if(n.variants[e]===void 0){let t=n.sources.fragment.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE "+e),r=Sn(n.gl,n.sources.vertex,t);n.variants[e]=r?$i(n.gl,r):null}return n.variants[e]??n.fullLoc}function oo(n,e,t,r,i){n.sources||(n.sources={vertex:e,fragment:t,pVertex:r,pFragment:i});let a=n.gl,o=Sn(a,e,t);if(!o)return!1;n.vao=a.createVertexArray(),a.bindVertexArray(n.vao),n.fullLoc=$i(a,o),t.includes("#define AWAUI_PAINT")||(n.variants[3]=n.variants[4]=null),t.includes("#define AWAUI_BLEND")||(n.variants[5]=n.variants[6]=null);let l=t.replace("#define AWAUI_SIMPLE 0","#define AWAUI_SIMPLE 1");if(l!==t){let c=Sn(a,e,l);c&&(n.solidLoc=$i(a,c))}if(n.loc=n.solidLoc??n.fullLoc,r&&i){let c=Sn(a,r,i);if(!c)return!1;n.perspectiveProgram=c,n.perspectiveVao=a.createVertexArray(),a.useProgram(c),n.perspectiveLoc={target:a.getUniformLocation(c,"u_target"),dst:a.getUniformLocation(c,"u_dst"),targetSize:a.getUniformLocation(c,"u_targetSize"),flipY:a.getUniformLocation(c,"u_flipY")},a.uniform1i(a.getUniformLocation(c,"u_coverage"),0),a.uniform1i(a.getUniformLocation(c,"u_clip"),2),a.uniform1i(a.getUniformLocation(c,"u_dstTex"),3),a.uniform1i(a.getUniformLocation(c,"u_clips"),4),a.useProgram(n.loc.program)}return n.solidLoc?.layer&&t.includes("sampler2D u_layer;")&&(n.maskFallback=Xa(a,bi,a.R8),n.layerFallback=Xa(a,ao,a.RGBA8),a.activeTexture(a.TEXTURE0),n.activeTexSlot=0),a.disable(a.DEPTH_TEST),a.disable(a.CULL_FACE),a.disable(a.SCISSOR_TEST),a.disable(a.BLEND),n.blendMode=0,!0}function so(n,e){let t=n.gl;e.tex&&t.deleteTexture(e.tex),e.fbo&&t.deleteFramebuffer(e.fbo),e.readFbo&&t.deleteFramebuffer(e.readFbo),e.drawFbo&&t.deleteFramebuffer(e.drawFbo)}function Fs(n,e,t,r,i,a,o){let l=n.gl,c=l.createTexture();l.activeTexture(l.TEXTURE0),n.activeTexSlot=0,n.boundTex[0]=-1,l.bindTexture(l.TEXTURE_2D,c),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MIN_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_MAG_FILTER,l.NEAREST),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_S,l.CLAMP_TO_EDGE),l.texParameteri(l.TEXTURE_2D,l.TEXTURE_WRAP_T,l.CLAMP_TO_EDGE);let f=i===2?l.R8:i===3&&l.RGBA16F?l.RGBA16F:l.RGBA8,u=(o||i===2)&&t>=32&&r>=32,m=u&&t<2048&&(t&t-1)===0?t+1:t,g=u&&r<2048&&(r&r-1)===0?r+1:r;l.texStorage2D(l.TEXTURE_2D,1,f,m,g);let p={tex:c,fbo:null,readFbo:null,drawFbo:null,w:t,h:r,format:i,usage:a,filter:0};if(o){let h=l.createFramebuffer();l.bindFramebuffer(l.FRAMEBUFFER,h),l.framebufferTexture2D(l.FRAMEBUFFER,l.COLOR_ATTACHMENT0,l.TEXTURE_2D,c,0),l.checkFramebufferStatus(l.FRAMEBUFFER)!==l.FRAMEBUFFER_COMPLETE&&console.error("AwAUI WebGL framebuffer incomplete for texture "+e),p.fbo=h,l.bindFramebuffer(l.FRAMEBUFFER,null)}n.textures.set(e,p)}function lo(n,e){if(e.fbo)return e.fbo;if(e.readFbo)return e.readFbo;let t=n.gl,r=t.createFramebuffer();return t.bindFramebuffer(t.READ_FRAMEBUFFER,r),t.framebufferTexture2D(t.READ_FRAMEBUFFER,t.COLOR_ATTACHMENT0,t.TEXTURE_2D,e.tex,0),e.readFbo=r,r}function Os(n,e){if(e.fbo)return e.fbo;if(e.drawFbo)return e.drawFbo;let t=n.gl,r=t.createFramebuffer();return t.bindFramebuffer(t.DRAW_FRAMEBUFFER,r),t.framebufferTexture2D(t.DRAW_FRAMEBUFFER,t.COLOR_ATTACHMENT0,t.TEXTURE_2D,e.tex,0),e.drawFbo=r,r}function Ms(n,e,t,r,i,a,o,l,c,f){let u=n.textures.get(e);if(!u)return;let m=n.gl;n.activeTexSlot!==0&&(m.activeTexture(m.TEXTURE0),n.activeTexSlot=0),n.boundTex[0]!==e&&(m.bindTexture(m.TEXTURE_2D,u.tex),n.boundTex[0]=e),n.unpackAligned||(m.pixelStorei(m.UNPACK_ALIGNMENT,1),n.unpackAligned=!0),m.texSubImage2D(m.TEXTURE_2D,0,t,r,i,a,u.format===2?m.RED:m.RGBA,m.UNSIGNED_BYTE,Mt(o,l+c,f))}function Ws(n,e,t,r,i,a,o,l,c){let f=n.gl,u=e===0?null:n.textures.get(e),m=n.textures.get(o);if(!m)return;let g=u?u.h:n.canvas.height;f.disable(f.SCISSOR_TEST),f.bindFramebuffer(f.READ_FRAMEBUFFER,u?lo(n,u):null),f.bindFramebuffer(f.DRAW_FRAMEBUFFER,Os(n,m));let p=e===0?g-r:r,h=e===0?g-(r+a):r+a;f.blitFramebuffer(t,p,t+i,h,l,c,l+i,c+a,f.COLOR_BUFFER_BIT,f.NEAREST)}function Ns(n,e,t,r){let i=n.gl;if(n.activeTexSlot!==4&&(i.activeTexture(i.TEXTURE4),n.activeTexSlot=4),n.boundTex[4]=-1,n.clipTexture?i.bindTexture(i.TEXTURE_2D,n.clipTexture):(n.clipTexture=i.createTexture(),n.clipCapacity=0,i.bindTexture(i.TEXTURE_2D,n.clipTexture),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,i.NEAREST),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_S,i.CLAMP_TO_EDGE),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_WRAP_T,i.CLAMP_TO_EDGE)),r<=0||r%64!==0){n.clipCapacity===0&&(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,1,0,i.RGBA,i.FLOAT,null),n.clipCapacity=1);return}let a=r/64,o=Mt(e,t,r),l=new Float32Array(o.buffer,o.byteOffset,r>>2);a<=n.clipCapacity&&typeof i.texSubImage2D=="function"?i.texSubImage2D(i.TEXTURE_2D,0,0,0,4,a,i.RGBA,i.FLOAT,l):(i.texImage2D(i.TEXTURE_2D,0,i.RGBA32F,4,a,0,i.RGBA,i.FLOAT,l),n.clipCapacity=a)}function zs(n,e,t,r,i,a,o,l){let c=n.gl,f=Za(t);n.activeTexSlot!==0&&(c.activeTexture(c.TEXTURE0),n.activeTexSlot=0),n.boundTex[0]=e;let u=n.textures.get(e);if(u)c.bindTexture(c.TEXTURE_2D,u.tex),u.w=r,u.h=i;else{let p=c.createTexture();c.bindTexture(c.TEXTURE_2D,p),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MIN_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_MAG_FILTER,c.NEAREST),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_S,c.CLAMP_TO_EDGE),c.texParameteri(c.TEXTURE_2D,c.TEXTURE_WRAP_T,c.CLAMP_TO_EDGE),u={tex:p,fbo:null,readFbo:null,drawFbo:null,w:r,h:i,format:a,usage:1,filter:0},n.textures.set(e,u)}if(!f)return;c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,o?1:0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,l?1:0);let m=a===3&&c.RGBA16F?c.RGBA16F:c.RGBA8,g=a===3&&c.HALF_FLOAT?c.HALF_FLOAT:c.UNSIGNED_BYTE;c.texImage2D(c.TEXTURE_2D,0,m,c.RGBA,g,f),c.UNPACK_FLIP_Y_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_FLIP_Y_WEBGL,0),c.UNPACK_PREMULTIPLY_ALPHA_WEBGL!==void 0&&c.pixelStorei(c.UNPACK_PREMULTIPLY_ALPHA_WEBGL,0)}function Hs(n,e,t){if(n.boundBuffer===e&&n.boundOffset===t&&n.boundAttribPipeline===n.activePipeline)return;let r=n.gl;if(r.bindBuffer(r.ARRAY_BUFFER,e),n.activePipeline===4){if(!n.pVaoConfigured){for(let i=0;i<8;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.pVaoConfigured=!0}for(let i=0;i<8;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,128,t+i*16)}else if(n.activePipeline===10){if(!n.tVaoConfigured){for(let i=0;i<9;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.tVaoConfigured=!0}for(let i=0;i<9;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,144,t+i*16)}else{if(!n.vaoConfigured){for(let i=0;i<11;i++)r.enableVertexAttribArray(i),r.vertexAttribDivisor(i,1);n.vaoConfigured=!0}for(let i=0;i<10;i++)r.vertexAttribPointer(i,4,r.FLOAT,!1,176,t+i*16);r.vertexAttribIPointer(10,4,r.UNSIGNED_INT,176,t+160)}n.boundBuffer=e,n.boundOffset=t,n.boundAttribPipeline=n.activePipeline}function qs(n,e){let t=n.gl,r;n.vboUsed<n.vboPool.length?r=n.vboPool[n.vboUsed++]:(r={buf:t.createBuffer(),cap:0},n.vboPool.push(r),n.vboUsed++),t.bindBuffer(t.ARRAY_BUFFER,r.buf);let i=e.byteLength;return i<=r.cap&&typeof t.bufferSubData=="function"?t.bufferSubData(t.ARRAY_BUFFER,0,e):(t.bufferData(t.ARRAY_BUFFER,e,t.DYNAMIC_DRAW??t.STATIC_DRAW),r.cap=i),r.buf}function co(n){n.buffers&&n.buffers.clear(),n.vboUsed=0,n.instance=null,n.boundBuffer=null,n.boundOffset=-1,n.boundAttribPipeline=-1}function Si(n,e){if(e&&n.vboPool)for(let t=0;t<n.vboPool.length;t++)n.gl.deleteBuffer(n.vboPool[t].buf);n.vboPool&&(n.vboPool.length=0),co(n)}function uo(n,e,t,r,i){let a=Ot.get(n);if(!a)return 2;if(a.lost||a.gl.isContextLost())return 1;try{let o=Mt(r,0,i),l=Mt(e,0,t),c=new DataView(l.buffer,l.byteOffset,l.byteLength);return js(a,c,o,0),a.gl.isContextLost()?(io(a),1):0}catch(o){return console.error("AwAUI WebGL interpreter failed: "+(o&&o.stack?o.stack:o)),2}finally{co(a)}}function js(n,e,t,r){let i=n.gl,a=0,o=()=>{let f=e.getInt32(a,!0);return a+=4,f},l=()=>{let f=e.getFloat32(a,!0);return a+=4,f},c=()=>e.getUint8(a++);for(;a<e.byteLength;){let f=e.getUint8(a++);switch(f){case 1:{let u=o(),m=o(),g=o(),p=c(),h=c(),w=c();Fs(n,u,m,g,p,h,w!==0);break}case 2:{let u=o(),m=n.textures.get(u);if(m){so(n,m),n.textures.delete(u);for(let g=0;g<n.boundTex.length;g++)n.boundTex[g]===u&&(n.boundTex[g]=-1)}break}case 3:{let u=o(),m=o(),g=o(),p=o(),h=o(),w=o(),S=o();Ms(n,u,m,g,p,h,t,r,w,S);break}case 4:{let u=o(),m=o(),g=o(),p=o(),h=o(),w=o(),S=o(),M=o();Ws(n,u,m,g,p,h,w,S,M);break}case 5:{let u=o(),m=o(),g=o(),p=c(),h=l(),w=l(),S=l(),M=l();if(n.passTarget=u,u===0)n.canvas.width!==m&&(n.canvas.width=m),n.canvas.height!==g&&(n.canvas.height=g),i.bindFramebuffer(i.FRAMEBUFFER,null),n.passHeight=n.canvas.height;else{let x=n.textures.get(u);if(!x||!x.fbo)throw new Error("Render target texture "+u+" is missing.");i.bindFramebuffer(i.FRAMEBUFFER,x.fbo),n.passHeight=x.h}n.targetWidth=m,n.targetHeight=g,n.activePipeline=0,n.hasUniformTarget=!1,n.hasUniformDst=!1,n.boundBuffer=null,n.boundOffset=-1,i.viewport(0,0,m,g),i.disable(i.SCISSOR_TEST),_i(n,n.loc),i.colorMask(!0,!0,!0,!0),p===1?(i.clearColor(h,w,S,M),i.clear(i.COLOR_BUFFER_BIT)):p===2&&u!==0&&i.invalidateFramebuffer(i.DRAW_FRAMEBUFFER,[i.COLOR_ATTACHMENT0]);break}case 6:i.disable(i.SCISSOR_TEST);break;case 7:{let u=c(),m=c();if(u===0)n.activePipeline!==0&&(n.activePipeline=0,n.boundBuffer=null,_i(n,n.loc));else if(u===4){if(!n.perspectiveProgram)throw new Error("PerspectiveQuad pipeline is not initialized.");n.activePipeline!==4&&(n.activePipeline=4,n.boundBuffer=null,i.useProgram(n.perspectiveProgram),i.bindVertexArray(n.perspectiveVao),n.perspectiveLoc.targetSize&&i.uniform2f(n.perspectiveLoc.targetSize,n.targetWidth,n.targetHeight),n.perspectiveLoc.flipY&&i.uniform1f(n.perspectiveLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.perspectiveLoc.target&&i.uniform4f(n.perspectiveLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.perspectiveLoc.dst&&i.uniform4f(n.perspectiveLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else if(u===10){if(!n.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");n.activePipeline!==10&&(n.activePipeline=10,n.boundBuffer=null,i.useProgram(n.triangleProgram),i.bindVertexArray(n.triangleVao),n.triangleLoc.targetSize&&i.uniform2f(n.triangleLoc.targetSize,n.targetWidth,n.targetHeight),n.triangleLoc.flipY&&i.uniform1f(n.triangleLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.triangleLoc.target&&i.uniform4f(n.triangleLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.triangleLoc.dst&&i.uniform4f(n.triangleLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else throw new Error("Unknown pipeline kind "+u+".");let g=m===0?0:1;if(n.blendMode!==g)if(n.blendMode=g,g===0)i.disable(i.BLEND);else if(u===10){if(!n.triangleProgram)throw new Error("TriangleMesh pipeline is not initialized.");n.activePipeline!==10&&(n.activePipeline=10,n.boundBuffer=null,i.useProgram(n.triangleProgram),i.bindVertexArray(n.triangleVao),n.triangleLoc.targetSize&&i.uniform2f(n.triangleLoc.targetSize,n.targetWidth,n.targetHeight),n.triangleLoc.flipY&&i.uniform1f(n.triangleLoc.flipY,n.passTarget===0?1:0),n.hasUniformTarget&&n.triangleLoc.target&&i.uniform4f(n.triangleLoc.target,n.lastUniformTarget[0],n.lastUniformTarget[1],n.lastUniformTarget[2],n.lastUniformTarget[3]),n.hasUniformDst&&n.triangleLoc.dst&&i.uniform4f(n.triangleLoc.dst,n.lastUniformDst[0],n.lastUniformDst[1],n.lastUniformDst[2],n.lastUniformDst[3]))}else i.enable(i.BLEND),i.blendEquation(i.FUNC_ADD),i.blendFuncSeparate(i.ONE,i.ONE_MINUS_SRC_ALPHA,i.ONE,i.ONE_MINUS_SRC_ALPHA);break}case 8:{let u=o(),m=o(),g=o(),p=o();i.enable(i.SCISSOR_TEST);let h=n.passTarget===0?n.passHeight-(m+p):m;i.scissor(u,h,g,p);break}case 9:{let u=c(),m=o(),g=c(),p=n.textures.get(m);if(!p)break;let h=n.boundTex[u]!==m,w=p.filter!==g;if((h||w)&&(n.activeTexSlot!==u&&(i.activeTexture(i.TEXTURE0+u),n.activeTexSlot=u),h&&(i.bindTexture(i.TEXTURE_2D,p.tex),n.boundTex[u]=m),w)){let S=g===1?i.LINEAR:i.NEAREST;i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MIN_FILTER,S),i.texParameteri(i.TEXTURE_2D,i.TEXTURE_MAG_FILTER,S),p.filter=g}break}case 10:{let u=c(),m=o(),g=o(),p=o(),h=o(),w=o();if(u===0){let S=n.buffers.get(m);if(!S){let M=Mt(t,r+h,w);S={buffer:qs(n,M),data:n.solidLoc?new DataView(M.buffer,M.byteOffset,M.byteLength):null,rangeOffset:g,rangeLength:p},n.buffers.set(m,S)}S.rangeOffset=g,S.rangeLength=p,n.instance=S}else if(u===2){let S=n.instance&&n.buffers.get(m)===n.instance&&n.instance.rangeOffset===g&&n.instance.rangeLength===p;Ns(n,t,r+h+g,S?0:p)}break}case 11:{let u=c(),m=o(),g=o(),p=n.activePipeline===4?n.perspectiveLoc:n.activePipeline===10?n.triangleLoc:n.loc;if(u!==1||!p)break;let h=Mt(t,r+m,g),w=new DataView(h.buffer,h.byteOffset,h.byteLength);if(g>=16){let S=w.getFloat32(0,!0),M=w.getFloat32(4,!0),x=w.getFloat32(8,!0),C=w.getFloat32(12,!0);n.lastUniformTarget[0]=S,n.lastUniformTarget[1]=M,n.lastUniformTarget[2]=x,n.lastUniformTarget[3]=C,n.hasUniformTarget=!0,p.target&&i.uniform4f(p.target,S,M,x,C)}if(g>=32){let S=w.getFloat32(16,!0),M=w.getFloat32(20,!0),x=w.getFloat32(24,!0),C=w.getFloat32(28,!0);n.lastUniformDst[0]=S,n.lastUniformDst[1]=M,n.lastUniformDst[2]=x,n.lastUniformDst[3]=C,n.hasUniformDst=!0,p.dst&&i.uniform4f(p.dst,S,M,x,C)}break}case 12:{let u=o(),m=o(),g=o();if(!n.instance||u<=0||m<=0)break;let p=n.activePipeline===4?128:n.activePipeline===10?144:176,h=n.instance.rangeOffset+g*p;if(n.solidLoc&&n.activePipeline===0){let w=Gs(n,n.instance.data,h,m);w!==n.loc&&_i(n,w),w.layer&&n.maskFallback&&w.samplers!==n.quadBits&&Ds(i,w,n.quadBits)}Hs(n,n.instance.buffer,h),i.drawArraysInstanced(i.TRIANGLE_STRIP,0,u,m);break}case 13:{let u=o(),m=o(),g=o(),p=o(),h=o(),w=o();Vs(n,ks.get(w),u,m,g,p,h,0);break}case 14:i.flush();break;case 15:{let u=o(),m=o(),g=o(),p=o(),h=c(),w=c(),S=c();zs(n,u,m,g,p,h,w!==0,S!==0);break}default:throw new Error("Unknown WebGL command opcode "+f+".")}}}function Vs(n,e,t,r,i,a,o,l){let c=n.gl,f=t===0?null:n.textures.get(t);if(!f&&t!==0)return;let u=f?f.h:n.canvas.height;c.bindFramebuffer(c.FRAMEBUFFER,f?lo(n,f):null);let m=new Uint8Array(a*o*4);c.readPixels(r,f?i:u-(i+o),a,o,c.RGBA,c.UNSIGNED_BYTE,m);let g=f?f.format:0,p=g===2?1:4,h=Mt(e,l,a*o*p),w=t===0;for(let S=0;S<o;S++){let M=(w?o-1-S:S)*a*4;if(p===1){let x=S*a;for(let C=0;C<a;C++)h[x+C]=m[M+C*4]}else if(g===1){let x=S*a*4;for(let C=0;C<a*4;C+=4)h[x+C]=m[M+C+2],h[x+C+1]=m[M+C+1],h[x+C+2]=m[M+C],h[x+C+3]=m[M+C+3]}else h.set(m.subarray(M,M+a*4),S*a*4)}}var Ks={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:ge},Ys={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:ge},rn=class n{constructor(e,t,r,i,a,o,l,c){y(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities","System.Object"],n.prototype,null,"AwAUI.Render.Rhi.GpuCapabilities"),this.$backing$MaxTextureSize=e|0,this.$backing$SupportsGpuTimestamps=!!t,this.$backing$SupportsFramebufferFetch=!!r,this.$backing$SupportsFusedFilterLayer=!!i,this.$backing$SupportsSpecializedPipelines=!!a,this.$backing$SupportsPerspectiveQuad=!!o,this.$backing$SupportsCapsuleQuad=!!l,this.$backing$SupportsMaxBlend=!!c}$backing$MaxTextureSize=0;$backing$SupportsCapsuleQuad=!1;$backing$SupportsCapsuleRuns=!1;$backing$SupportsCircleRuns=!1;$backing$SupportsDualSourceBlend=!1;$backing$SupportsFramebufferFetch=!1;$backing$SupportsFusedFilterLayer=!1;$backing$SupportsGpuTimestamps=!1;$backing$SupportsMaxBlend=!1;$backing$SupportsPerspectiveQuad=!1;$backing$SupportsSegmentCapQuad=!1;$backing$SupportsSolidQuads=!1;$backing$SupportsSpecializedPipelines=!1;$backing$SupportsTriangleMesh=!1;get_MaxTextureSize(){return s(this).$backing$MaxTextureSize}get_SupportsFramebufferFetch(){return s(this).$backing$SupportsFramebufferFetch}get_SupportsFusedFilterLayer(){return s(this).$backing$SupportsFusedFilterLayer}get_SupportsSpecializedPipelines(){return s(this).$backing$SupportsSpecializedPipelines}get_SupportsSolidQuads(){return s(this).$backing$SupportsSolidQuads}get_SupportsPerspectiveQuad(){return s(this).$backing$SupportsPerspectiveQuad}get_SupportsCapsuleQuad(){return s(this).$backing$SupportsCapsuleQuad}get_SupportsMaxBlend(){return s(this).$backing$SupportsMaxBlend}get_SupportsCircleRuns(){return s(this).$backing$SupportsCircleRuns}get_SupportsSegmentCapQuad(){return s(this).$backing$SupportsSegmentCapQuad}get_SupportsCapsuleRuns(){return s(this).$backing$SupportsCapsuleRuns}get_SupportsDualSourceBlend(){return s(this).$backing$SupportsDualSourceBlend}get_SupportsTriangleMesh(){return s(this).$backing$SupportsTriangleMesh}set_SupportsTriangleMesh(e){this.$backing$SupportsTriangleMesh=!!e}},In=class{DeviceLost=null;get_TextureUploadCallCost(){return 2048}IsTextureInUse(e){return 0}TrimMemory(e){}add_DeviceLost(e){let t,r=this.DeviceLost;do{t=r;let i=le(At(t,e),"System.Action");r=Te(V(this,"DeviceLost",fo),i,t)}while(r!==t)}remove_DeviceLost(e){let t,r=this.DeviceLost;do{t=r;let i=le(wt(t,e),"System.Action");r=Te(V(this,"DeviceLost",fo),i,t)}while(r!==t)}OnDeviceLost(){(0,s(this).DeviceLost)?.()}$ctor(){}},En=class n{constructor(e,t,r,i,a){y(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo","System.Object"],n.prototype,null,"AwAUI.Render.Rhi.GpuDeviceInteropInfo",["$backing$AdapterLuid","$backing$DeviceUuid"]),this.$backing$SupportedHandleKinds=e??ie("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind[]",Xs),this.$backing$SupportedSyncKinds=t??ie("[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind[]",Qs);let o=d(r);this.$backing$AdapterLuid=d(o,this.$backing$AdapterLuid);let l=d(i);this.$backing$DeviceUuid=d(l,this.$backing$DeviceUuid),this.$backing$NativeDeviceHandle=a}$backing$AdapterLuid=new Yt;$backing$DeviceUuid=new Yt;$backing$NativeDeviceHandle=0;$backing$SupportedHandleKinds=null;$backing$SupportedSyncKinds=null};function fo(n,e){return K(n,e,()=>n[e],t=>{n[e]=t})}A(new URL("./AwAUI/Render/Rhi/GpuDevice.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuCapabilities",rn.prototype,null,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuDeviceInteropInfo",En.prototype,null,[],!1]],[],[],[],null);function Xs(n){return Ae(R(j(Uint8Array),n,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",null),null,Ks)}function Qs(n){return Ae(R(j(Uint8Array),n,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",null),null,Ys)}var Cn=class{UploadTextureImmediate(e,t,r,i){let a=d(t);this.UploadTexture(e,a,r,i)}AcquireExternalSync(e,t){return 1}ReleaseExternalSync(e,t){}$ctor(){}},xn=class{$ctor(){}},Pr=class n{constructor(){y(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Render.Rhi.GpuRenderPassDesc")}$backing$ClearColor=new We;$backing$Load=0;$backing$Target=null;static $copy(e,t){return t??=new n,t.$backing$ClearColor=d(e.$backing$ClearColor,t.$backing$ClearColor),t.$backing$Load=e.$backing$Load,t.$backing$Target=e.$backing$Target,t}$fieldsEqual(e){return!(!$(this.$backing$Target,e.$backing$Target,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture")||!$(this.$backing$Load,e.$backing$Load,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")||!$(this.$backing$ClearColor,e.$backing$ClearColor,"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return(this.$backing$Target??null)!==null?Z(this.$backing$Target,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture"):Z(this.$backing$Load,"[AwAUI.Render]AwAUI.Render.Rhi.GpuLoadAction")}static $new(e,t,r){let i=new n;return i.$ctor(e,t,r),i}$ctor(e,t,r){this.$backing$Target=e??(()=>{throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"target")})(),this.$backing$Load=t,this.$backing$ClearColor=d(r,this.$backing$ClearColor)}get_Target(){return this.$backing$Target}get_Load(){return this.$backing$Load}get_ClearColor(){return d(this.$backing$ClearColor)}},Un=class{$ctor(){}};A(new URL("./AwAUI/Render/Rhi/GpuCommandList.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPassDesc",Pr.prototype,Pr.$copy,[],!1]],[],[],["../../Color.js"],null);var ft=class n{$backing$IsDisposed=!1;get_IsDisposed(){return s(this).$backing$IsDisposed}set_IsDisposed(e){s(this).$backing$IsDisposed=!!e}Dispose(){n.prototype.get_IsDisposed.call(this)||(n.prototype.set_IsDisposed.call(this,1),s(this).Release())}$ctor(){}},Pn=class extends ft{$backing$Length=0;$ctor(e){ft.prototype.$ctor.call(this),s(this).$backing$Length=e|0}get_Length(){return this.$backing$Length}},an=class n{constructor(){y(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Render.Rhi.GpuBufferRange")}$backing$Buffer=null;$backing$Length=0;$backing$Offset=0;static $copy(e,t){return t??=new n,t.$backing$Buffer=e.$backing$Buffer,t.$backing$Length=e.$backing$Length,t.$backing$Offset=e.$backing$Offset,t}$fieldsEqual(e){return!(!$(this.$backing$Buffer,e.$backing$Buffer,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer")||!$(this.$backing$Offset,e.$backing$Offset,"System.Int32")||!$(this.$backing$Length,e.$backing$Length,"System.Int32"))}$hashCode(){return(this.$backing$Buffer??null)!==null?Z(this.$backing$Buffer,"[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer"):Z(this.$backing$Offset,"System.Int32")}static $new(e,t,r){let i=new n;return i.$ctor(e,t,r),i}$ctor(e,t,r){this.$backing$Buffer=e,this.$backing$Offset=t|0,this.$backing$Length=r|0}get_Buffer(){return this.$backing$Buffer}get_Offset(){return this.$backing$Offset}get_Length(){return this.$backing$Length}},Rn=class extends ft{PrepareForFrame(e){}get_SupportsCopy(){return 0}$ctor(){ft.prototype.$ctor.call(this)}},tt=class extends ft{$backing$Format=0;$backing$Height=0;$backing$Usage=0;$backing$Width=0;$ctor(e,t,r,i){ft.prototype.$ctor.call(this),s(this).$backing$Width=e|0,this.$backing$Height=t|0,this.$backing$Format=r,this.$backing$Usage=i}get_Width(){return s(this).$backing$Width}get_Height(){return s(this).$backing$Height}get_Size(){return Ue.$new(this.get_Width(),this.get_Height())}get_Format(){return this.$backing$Format}get_Usage(){return this.$backing$Usage}static BytesPerPixel(e){switch(e|0){case 2:return 1;case 3:return 8;default:return 4}}},Rr=class n{constructor(){y(this,["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Render.Rhi.GpuTextureDesc")}$backing$Format=0;$backing$Height=0;$backing$Label=null;$backing$Usage=0;$backing$Width=0;static $copy(e,t){return t??=new n,t.$backing$Format=e.$backing$Format,t.$backing$Height=e.$backing$Height,t.$backing$Label=e.$backing$Label,t.$backing$Usage=e.$backing$Usage,t.$backing$Width=e.$backing$Width,t}$fieldsEqual(e){return!(!$(this.$backing$Width,e.$backing$Width,"System.Int32")||!$(this.$backing$Height,e.$backing$Height,"System.Int32")||!$(this.$backing$Format,e.$backing$Format,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureFormat")||!$(this.$backing$Usage,e.$backing$Usage,"[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureUsage")||!$(this.$backing$Label,e.$backing$Label,"System.String"))}$hashCode(){return Z(this.$backing$Width,"System.Int32")}static $new(e,t,r,i,a){let o=new n;return o.$ctor(e,t,r,i,a),o}$ctor(e,t,r,i,a){if((e|0)<=0)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"width");if((t|0)<=0)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"height");this.$backing$Width=e|0,this.$backing$Height=t|0,this.$backing$Format=r,this.$backing$Usage=i,this.$backing$Label=a}get_Width(){return this.$backing$Width}get_Height(){return this.$backing$Height}get_Format(){return this.$backing$Format}get_Usage(){return this.$backing$Usage}};A(new URL("./AwAUI/Render/Rhi/GpuResources.js",import.meta.url).href,[["[AwAUI.Render]AwAUI.Render.Rhi.GpuBufferRange",an.prototype,an.$copy,[],!1],["[AwAUI.Render]AwAUI.Render.Rhi.GpuTextureDesc",Rr.prototype,Rr.$copy,[],!1]],[],[],["../../Pixels.js"],null);var Tn=class n extends Pn{constructor(e,t,r){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuBuffer","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLBuffer"),Pn.prototype.$ctor.call(this,t),this.$backing$Id=e|0,this.$backing$DataOffset=r|0}$backing$DataOffset=0;$backing$Id=0;get_Id(){return this.$backing$Id}get_DataOffset(){return this.$backing$DataOffset}Release(){}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},He=class n extends Un{constructor(e){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission","[AwAUI.Render]AwAUI.Render.Rhi.GpuSubmission","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLSubmission"),Un.prototype.$ctor.call(this),this._error=e}_error=null},Wt=class n extends tt{constructor(e,t,r,i,a,o,l,c,f,u){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuTexture","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLTexture"),tt.prototype.$ctor.call(this,r,i,a,o),this._device=e,this.$backing$Id=t|0,this.$backing$Owned=!!l,this.$backing$ExternalCanvasHandle=c|0,this.$backing$ExternalFlipY=!!f,this.$backing$ExternalPremultiplyAlpha=!!u}$backing$ExternalCanvasHandle=0;$backing$ExternalFlipY=!1;$backing$ExternalPremultiplyAlpha=!1;$backing$GpuCreated=!1;$backing$Id=0;$backing$Owned=!1;_device=null;get_Id(){return this.$backing$Id}get_GpuCreated(){return this.$backing$GpuCreated}set_GpuCreated(e){this.$backing$GpuCreated=!!e}get_Owned(){return this.$backing$Owned}get_ExternalCanvasHandle(){return this.$backing$ExternalCanvasHandle}get_IsExternal(){return(this.get_ExternalCanvasHandle()|0)>0?1:0}get_ExternalFlipY(){return this.$backing$ExternalFlipY}get_ExternalPremultiplyAlpha(){return this.$backing$ExternalPremultiplyAlpha}Release(){this.get_Owned()&&s(this._device).ReleaseTexture(this)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};A(new URL("./AwAUI/Rhi/WebGL/WebGLResources.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer",Tn.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSubmission",He.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture",Wt.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js"],null);var Zs={type:"[AwAUI.Render]AwAUI.Render.Rhi.GpuPipelineKind",width:8,unsigned:!0,flags:!1,names:["Quad","QuadFast","QuadFilter","QuadFramebufferFetch","PerspectiveQuad","QuadGlass","CircleRun","QuadLcd","CapsuleRun","QuadSolid","TriangleMesh"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},kn=class n extends Cn{constructor(e,t){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList","[AwAUI.Render]AwAUI.Render.Rhi.GpuCommandList","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandList"),this._readbacks=oe("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLReadback>",null),Cn.prototype.$ctor.call(this),this._device=e,this._encoder=t}_device=null;_done=!1;_encoder=null;_pass=null;_present=!1;_readbacks=null;_submission=null;_submitted=!1;Upload(e,t){if(this.ThrowIfDone(),(t|0)<16||t&t-1)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"alignment");let r=s(this._encoder).AppendData(e,4);return an.$new(new Tn(s(this._device).AllocateBufferId(),he(e),r),0,he(e))}UploadTexture(e,t,r,i){this.ThrowIfDone(),this.ThrowIfInPass();let a=le(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!t.get_IsEmpty()){if((t.get_X()|0)<0||(t.get_Y()|0)<0||(t.get_Right()|0)>(s(a).get_Width()|0)||(t.get_Bottom()|0)>(a.get_Height()|0))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"region");let o=tt.BytesPerPixel(s(a).get_Format()),l=Math.imul(t.get_Width(),o);if((i|0)<l)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"rowBytes");let c=BigInt.asIntN(64,BigInt(i)*BigInt(t.get_Height()-1|0)+BigInt(l));if(BigInt(he(r))<c)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Not enough pixel data for the region.",null,"data");let f=this._encoder,u=s(a).get_Id(),m=d(t),g=a.get_Format();s(f).UploadTexture(u,m,r,i,g)}}CopyTexture(e,t,r,i,a){this.ThrowIfDone(),this.ThrowIfInPass();let o=le(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),l=le(r,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if((s(o).get_Format()|0)!==(s(l).get_Format()|0))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Texture formats must match.",null,"destination");if(!t.get_IsEmpty()){if((t.get_X()|0)<0||(t.get_Y()|0)<0||(t.get_Right()|0)>(s(o).get_Width()|0)||(t.get_Bottom()|0)>(o.get_Height()|0)||(i|0)<0||(a|0)<0||(i+t.get_Width()|0)>(s(l).get_Width()|0)||(a+t.get_Height()|0)>(l.get_Height()|0))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"sourceRect");let c=this._encoder,f=s(o).get_Id(),u=d(t),m=s(l).get_Id();s(c).CopyTexture(f,u,m,i,a)}}BeginRenderPass(e){this.ThrowIfDone(),this.ThrowIfInPass();let t=le(e.get().get_Target(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture");if(!(s(t).get_Usage()&2))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The texture is not a render target.",null,"desc");let r=this._encoder,i=s(t).get_Id(),a=t.get_Width(),o=t.get_Height(),l=e.get().get_Load(),c=d(e.get().get_ClearColor());s(r).BeginPass(i,a,o,l,c);let f=new Tr(this,this._encoder,t);return this._pass=f,this._pass}PassEnded(e){this._pass===e&&(this._pass=null)}Present(e){this.ThrowIfDone();let t=_(e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain")!==null?1:0;this._present=!!t}Submit(){if(this.ThrowIfDone(),(this._pass??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"End the render pass before submitting.",null,null);this._done=!0,this._present&&s(this._encoder).Present(),this._submitted=!0;let e=this._encoder;this._encoder=null;{let r=null;try{let i=this._device,a=s(e).get_CommandBuffer(),o=e.get_CommandLength(),l=e.get_DataBuffer(),c=e.get_DataLength(),f=s(i).Submit(a,o,l,c);this._submission=f}catch(i){throw r=H(i),i}finally{s(this._device).ReturnEncoder(e),r!==null&&q(r)}}let t=d(de(this._readbacks));{let r=null;try{for(;pe(t);){let i=me(t),a=this._submission;s(i).Attach(a)}}catch(i){throw r=H(i),i}finally{fe(t),r!==null&&q(r)}}return this._submission}ThrowIfDone(){if(this._done)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The command list has already been submitted or disposed.",null,null)}ThrowIfInPass(){if((this._pass??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not allowed while a render pass is open.",null,null)}Dispose(){if(!this._done){this._done=!0,this._pass?.End(),this._pass=null;let e=this._encoder;(e??null)!==null&&(this._encoder=null,s(this._device).ReturnEncoder(e))}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Tr=class n extends xn{constructor(e,t,r){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass","[AwAUI.Render]AwAUI.Render.Rhi.GpuRenderPass","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLRenderPass"),xn.prototype.$ctor.call(this),this._owner=e,this._encoder=t,this._target=r}_encoder=null;_ended=!1;_owner=null;_target=null;EnsureOpen(){if(this._ended)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"The render pass has ended.",null,null)}SetPipeline(e,t){if(this.EnsureOpen(),e&&(e|0)!==4&&(e|0)!==10){let r=jt(52,1);Se(r,"The WebGL2 backend does not implement the "),ve(r,pr(e,Zs)),Se(r," pipeline.");let i=Vt(r);throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],i??"Specified method is not supported.",null,null)}s(this._encoder).SetPipeline(e,t)}SetTexture(e,t,r){this.EnsureOpen();let i=le(t,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),a=this._encoder,o=s(i).get_Id();s(a).SetTexture(e,o,r)}SetBuffer(e,t){this.EnsureOpen();let r=_(t.get().get_Buffer(),"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLBuffer");if(r===null)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"The buffer was not created by this device.",null,"range");let i=this._encoder,a=s(r).get_Id(),o=t.get().get_Offset(),l=t.get().get_Length(),c=r.get_DataOffset(),f=r.get_Length();s(i).SetBuffer(e,a,o,l,c,f)}SetUniforms(e,t){if(this.EnsureOpen(),(he(t)|0)>4096)throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Uniform data is limited to 4 KB.",null,"data");let r=s(this._encoder).AppendData(t,4),i=this._encoder,a=he(t);s(i).SetUniforms(e,r,a)}DrawInstanced(e,t,r){this.EnsureOpen(),(e|0)>0&&(t|0)>0&&s(this._encoder).Draw(e,t,r)}End(){this._ended||(this._ended=!0,s(this._encoder).EndPass(),s(this._owner).PassEnded(this))}};A(new URL("./AwAUI/Rhi/WebGL/WebGLCommandList.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandList",kn.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLRenderPass",Tr.prototype,null,[],!1]],[],[],["../../Render/Rhi/GpuCommandList.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var on=class n{constructor(e){y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLCommandWriter"),this._buffer=R(j(Uint8Array),16>=e?16:e,"System.Byte",null)}_buffer=null;_length=0;get_Buffer(){return this._buffer}get_Length(){return this._length}Clear(){this._length=0}Ensure(e){let t=this._length+e|0;if(t<=s(this._buffer).length)return;let r=s(this._buffer).length;for(;r<t;)r=r<=1073741823?r*2|0:t;Da(V(this,"_buffer",Js),r,"System.Byte[]",el)}WriteByte(e){this.Ensure(1);let t=this._buffer,r=this._length;this._length=r+1|0,ut(t,r,e|0,!1)}WriteInt32(e){this.Ensure(4),pa.WriteInt32LittleEndian(qt(this._buffer,this._length,4,null),e);let t=this._length;this._length=t+4|0}WriteFloat(e){this.WriteInt32(oa.SingleToInt32Bits(e))}WriteBytes(e){if(!na(e)){this.Ensure(he(e)),hr(e,qt(this._buffer,this._length,he(e),null));let t=this._length;this._length=t+he(e)|0}}Align(e){if((e|0)<=1)return this._length;let t=Ia(this._length,e);if(!t)return this._length;let r=e-t|0;this.Ensure(r),ta(qt(this._buffer,this._length,r,null),0);let i=this._length;return this._length=i+r|0,this._length}Append(e,t){let r=this.Align(t);return this.WriteBytes(e),r}};function Js(n,e){return K(n,e,()=>n[e],t=>{n[e]=t})}A(new URL("./AwAUI/Rhi/WebGL/WebGLCommandWriter.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLCommandWriter",on.prototype,null,[],!1]],[],[],[],null);function el(n){return R(j(Uint8Array),n,"System.Byte",null)}var sn=class{static FormatBgra=0;static FormatR8=0;static FormatRgba=0;static FormatRgba16F=0;static EncodeFormat(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;default:throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"format")}}static PackRows(e,t,r,i,a,o){let l=Bt(i,tt.BytesPerPixel(e)),c=(e|0)===1?1:0;for(let f=0;f<(a|0);f++){let u=ra(t,Math.imul(f,r),l);if(!c){s(o).WriteBytes(u);continue}for(let m=0;m<(i|0);m++){let g=m*4|0,p=Q(u,g+2|0).get();s(o).WriteByte(p);let h=Q(u,g+1|0).get();o.WriteByte(h);let w=Q(u,g).get();o.WriteByte(w);let S=Q(u,g+3|0).get();o.WriteByte(S)}}return Math.imul(l,a)}};A(new URL("./AwAUI/Rhi/WebGL/WebGLPixelConverter.js",import.meta.url).href,[],[],[],["../../Render/Rhi/GpuResources.js"],null);var dt=class n{constructor(){y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLEncoder"),this._commands=new on(1024),this._data=new on(4096)}_commands=null;_data=null;get_CommandBuffer(){return s(this._commands).get_Buffer()}get_CommandLength(){return s(this._commands).get_Length()}get_DataBuffer(){return s(this._data).get_Buffer()}get_DataLength(){return s(this._data).get_Length()}Reset(){s(this._commands).Clear(),s(this._data).Clear()}AppendData(e,t){return s(this._data).Append(e,t)}Op(e){s(this._commands).WriteByte(e)}CreateTexture(e,t,r,i,a){this.Op(1),s(this._commands).WriteInt32(e),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r);let o=this._commands,l=sn.EncodeFormat(i);s(o).WriteByte(l),s(this._commands).WriteByte(a),s(this._commands).WriteByte((a&2)!==0&255)}DestroyTexture(e){this.Op(2),s(this._commands).WriteInt32(e)}UploadTexture(e,t,r,i,a){s(this._data).Align(4);let o=s(this._data).get_Length(),l=sn.PackRows(a,r,i,t.get_Width(),t.get_Height(),this._data);this.Op(3),s(this._commands).WriteInt32(e);let c=this._commands,f=t.get_X();s(c).WriteInt32(f);let u=this._commands,m=t.get_Y();s(u).WriteInt32(m);let g=this._commands,p=t.get_Width();s(g).WriteInt32(p);let h=this._commands,w=t.get_Height();s(h).WriteInt32(w),s(this._commands).WriteInt32(o),s(this._commands).WriteInt32(l)}CopyTexture(e,t,r,i,a){this.Op(4),s(this._commands).WriteInt32(e);let o=this._commands,l=t.get_X();s(o).WriteInt32(l);let c=this._commands,f=t.get_Y();s(c).WriteInt32(f);let u=this._commands,m=t.get_Width();s(u).WriteInt32(m);let g=this._commands,p=t.get_Height();s(g).WriteInt32(p),s(this._commands).WriteInt32(r),s(this._commands).WriteInt32(i),s(this._commands).WriteInt32(a)}BeginPass(e,t,r,i,a){let o,l=n.Clamp01(a.get_A());this.Op(5),s(this._commands).WriteInt32(e),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r);let c=this._commands;switch(i|0){case 1:o=1;break;case 2:o=2;break;default:o=0}s(c).WriteByte(o);let f=this._commands,u=Math.fround(n.Clamp01(a.get_R())*l);s(f).WriteFloat(u);let m=this._commands,g=Math.fround(n.Clamp01(a.get_G())*l);s(m).WriteFloat(g);let p=this._commands,h=Math.fround(n.Clamp01(a.get_B())*l);s(p).WriteFloat(h),s(this._commands).WriteFloat(l)}static Clamp01(e){return e<0?0:e>1?1:e}EndPass(){this.Op(6)}SetPipeline(e,t){this.Op(7),s(this._commands).WriteByte(e),s(this._commands).WriteByte(t)}SetTexture(e,t,r){this.Op(9),s(this._commands).WriteByte(e&255),s(this._commands).WriteInt32(t),s(this._commands).WriteByte(r)}SetBuffer(e,t,r,i,a,o){this.Op(10),s(this._commands).WriteByte(e&255),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r),s(this._commands).WriteInt32(i),s(this._commands).WriteInt32(a),s(this._commands).WriteInt32(o)}SetUniforms(e,t,r){this.Op(11),s(this._commands).WriteByte(e&255),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r)}Draw(e,t,r){this.Op(12),s(this._commands).WriteInt32(e),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r)}Present(){this.Op(14)}ImportExternalTexture(e,t,r,i,a,o,l){this.Op(15),s(this._commands).WriteInt32(e),s(this._commands).WriteInt32(t),s(this._commands).WriteInt32(r),s(this._commands).WriteInt32(i);let c=this._commands,f=sn.EncodeFormat(a);s(c).WriteByte(f),s(this._commands).WriteByte(!!o&255),s(this._commands).WriteByte(!!l&255)}};A(new URL("./AwAUI/Rhi/WebGL/WebGLEncoder.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLEncoder",dt.prototype,null,[],!1]],[],[],["./WebGLCommandWriter.js","./WebGLPixelConverter.js"],null);var qe=class n{static $storage$backing$TriangleMeshFragmentSource=null;static get $backing$TriangleMeshFragmentSource(){return n.$ensureInitialized(),n.$storage$backing$TriangleMeshFragmentSource}static set $backing$TriangleMeshFragmentSource(e){n.$ensureInitialized(),n.$storage$backing$TriangleMeshFragmentSource=e}static $storageFragmentSource=null;static get FragmentSource(){return n.$ensureInitialized(),n.$storageFragmentSource}static set FragmentSource(e){n.$ensureInitialized(),n.$storageFragmentSource=e}static $storagePerspectiveFragmentSource=null;static get PerspectiveFragmentSource(){return n.$ensureInitialized(),n.$storagePerspectiveFragmentSource}static set PerspectiveFragmentSource(e){n.$ensureInitialized(),n.$storagePerspectiveFragmentSource=e}static $storagePerspectiveVertexSource=null;static get PerspectiveVertexSource(){return n.$ensureInitialized(),n.$storagePerspectiveVertexSource}static set PerspectiveVertexSource(e){n.$ensureInitialized(),n.$storagePerspectiveVertexSource=e}static $storageTriangleMeshVertexSource=null;static get TriangleMeshVertexSource(){return n.$ensureInitialized(),n.$storageTriangleMeshVertexSource}static set TriangleMeshVertexSource(e){n.$ensureInitialized(),n.$storageTriangleMeshVertexSource=e}static $storageVertexSource=null;static get VertexSource(){return n.$ensureInitialized(),n.$storageVertexSource}static set VertexSource(e){n.$ensureInitialized(),n.$storageVertexSource=e}static get_TriangleMeshFragmentSource(){return n.$backing$TriangleMeshFragmentSource}static BuildTriangleMeshFragmentSource(){return(Ua(Ee(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // \u69FD\u4F4D 0
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,0,Ca(`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // \u69FD\u4F4D 0
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`,"void main()",4)),`uniform highp sampler2D u_coverage;  // \u69FD\u4F4D 0
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

in vec2 v_uv;
in vec2 v_edge;`,`uniform highp sampler2D u_lut;       // \u69FD\u4F4D 1
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

in vec4 v_color;
in vec2 v_uv;`,4)??"")+`void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    uint flags = uint(v_params.z + 0.5);
    vec4 src = v_color;
    if ((flags & 1u) != 0u) {
        vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
        vec4 texel;
        if ((flags & 2u) == 0u) {
            texel = texelFetch(u_lut, ivec2(clamp(floor(v_uv), lo, hi)), 0);
        } else {
            vec2 f = v_uv - 0.5;
            vec2 i0 = floor(f);
            vec2 t = clamp(f - i0, 0.0, 1.0);
            ivec2 a = ivec2(clamp(i0, lo, hi));
            ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
            vec4 c00 = texelFetch(u_lut, ivec2(a.x, a.y), 0);
            vec4 c10 = texelFetch(u_lut, ivec2(b.x, a.y), 0);
            vec4 c01 = texelFetch(u_lut, ivec2(a.x, b.y), 0);
            vec4 c11 = texelFetch(u_lut, ivec2(b.x, b.y), 0);
            vec4 top = c00 + (c10 - c00) * t.x;
            vec4 bottom = c01 + (c11 - c01) * t.x;
            texel = top + (bottom - top) * t.y;
        }
        src *= texel;
    }
    src = clamp(src, vec4(0.0), vec4(1.0));

    float cov = v_params.x;
    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`}};A(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",qe,[["$backing$TriangleMeshFragmentSource","$storage$backing$TriangleMeshFragmentSource",!1]]]],[],()=>{qe.$ensureInitialized=()=>{qe.$ensureInitialized=()=>{};try{Fe(new URL("./AwAUI/Rhi/WebGL/WebGLShaderSources.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",()=>{qe.$backing$TriangleMeshFragmentSource=qe.BuildTriangleMeshFragmentSource()})}catch(n){let e=Ne("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLShaderSources",n);throw qe.$ensureInitialized=()=>{throw e},e}}});var Bn=class n extends Rn{constructor(e,t){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuSwapchain","[AwAUI.Render]AwAUI.Render.Rhi.GpuResource","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLSwapchain",["_size"]),Rn.prototype.$ctor.call(this),this._device=e;let r=d(t);this._size=d(r,this._size)}_device=null;_size=new Ue;_texture=null;get_Size(){return d(this._size)}get_Format(){return 0}Resize(e){let t=d(e);this._size=d(t,this._size)}AcquireNextTexture(){if(this._size.get_IsEmpty()||s(this._device).get_IsContextLost())return null;if(!((this._texture??null)!==null&&(s(this._texture).get_Width()|0)===(this._size.get_Width()|0)&&(s(this._texture).get_Height()|0)===(this._size.get_Height()|0))){let e=this._texture;(e??null)===null||e.Dispose();let t=new Wt(this._device,0,this._size.get_Width(),this._size.get_Height(),0,3,0,0,0,0);this._texture=t}return this._texture}Release(){let e=this._texture;(e??null)===null||e.Dispose(),this._texture=null}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};A(new URL("./AwAUI/Rhi/WebGL/WebGLSwapchain.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLSwapchain",Bn.prototype,null,[],!1]],[],[],["../../Pixels.js","../../Render/Rhi/GpuResources.js","./WebGLResources.js"],null);var tl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiNtHandle","DxgiGlobalHandle","IOSurface","DmaBufFd","VulkanOpaqueFd","HardwareBuffer","WebCanvasHandle"],values:[0n,1n,2n,3n,4n,5n,6n,7n],format:ge},nl={type:"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",width:8,unsigned:!0,flags:!1,names:["None","DxgiKeyedMutex","MetalSharedEvent","ExternalSemaphore","ImplicitSameQueue"],values:[0n,1n,2n,3n,4n],format:ge},Nt=class n extends In{constructor(e,t){super(),y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice","[AwAUI.Render]AwAUI.Render.Rhi.GpuDevice","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Rhi.WebGL.WebGLDevice"),this._textures=ua("System.Collections.Generic.HashSet<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this._pendingCreates=oe("System.Collections.Generic.List<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture>",null),this._pendingDestroys=oe("System.Collections.Generic.List<System.Int32>","System.Int32"),this._prologueEncoder=new dt,this._epilogueEncoder=new dt,this._reusableEncoder=new dt,this._combinedCommands=ie("System.Byte[]",mo),this._nextTextureId=1,this._nextBufferId=1,In.prototype.$ctor.call(this),this._canvasHandle=e|0;let r=new rn((t|0)<=0?4096:t,0,0,0,0,1,0,0);r.set_SupportsTriangleMesh(1),this._capabilities=r,Pe.Register(e,this)}DeviceRestored=null;_canvasHandle=0;_capabilities=null;_combinedCommands=null;_disposed=!1;_epilogueEncoder=null;_externalTextureCount=0;_imported=!1;_lost=!1;_needsTextureReconcile=!1;_nextBufferId=0;_nextTextureId=0;_pendingCreates=null;_pendingDestroys=null;_prologueEncoder=null;_reusableEncoder=null;_textures=null;static TryCreateAsync(e,t,r,i,a){let o=new Ln;return o.$builder=It(),o.canvasHandle=e|0,o.alpha=!!r,o.antialias=!!i,o.preserveDrawingBuffer=!!a,o.$state=-1,Tt(V(b(()=>o,l=>{o=d(l,o)}),"$builder",l=>K(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),o,l=>l.MoveNext()),kt(Et(o.$builder),"System.Threading.Tasks.Task<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")}get_Api(){return"WebGL2"}get_Capabilities(){return this._capabilities}get_IsContextLost(){return this._lost}GetInteropInfo(){this.ThrowIfDisposed();let e=Ae(R(j(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuHandleKind",[7]),null,tl),t=Ae(R(j(Uint8Array),1,"[AwAUI.Graphics]AwAUI.Graphics.Interop.ExternalGpuSyncKind",[4]),null,nl),r=this._canvasHandle,i=new Yt,a=d(i);return i=new Yt,new En(e,t,a,d(i),r)}CreateTexture(e){this.ThrowIfDisposed();let t=s(this.get_Capabilities()).get_MaxTextureSize();if((e.get().get_Width()|0)>(t|0)||(e.get().get_Height()|0)>(t|0)){let a=`Texture size ${e.get().get_Width()|0}x${e.get().get_Height()|0} exceeds the device limit ${t|0}.`;throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],a??"Specified argument was out of the range of valid values.",null,"desc")}let r=this._nextTextureId;this._nextTextureId=r+1|0;let i=new Wt(this,r,e.get().get_Width(),e.get().get_Height(),e.get().get_Format(),e.get().get_Usage(),1,0,0,0);return O(this._textures,i,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture"),re(this._pendingCreates,i),i}CreateSwapchain(e){if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"surface");if(this.ThrowIfDisposed(),(s(s(e).GetFeature$a9d29a463b545e87()??(()=>{throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The WebGL device requires a surface that provides IWebCanvasSurface.",null,null)})()).$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EIWebCanvasSurface$get_CanvasHandle()|0)!==(this._canvasHandle|0))throw E(["System.NotSupportedException","System.SystemException","System.Exception","System.Object"],"The surface belongs to a different WebGL canvas.",null,null);return new Bn(this,d(s(e).get_Size()))}BeginCommands(){this.ThrowIfDisposed();let e=this._reusableEncoder;return(e??null)!==null?(this._reusableEncoder=null,s(e).Reset()):e=new dt,new kn(this,e)}ReturnEncoder(e){this._disposed||(s(e).Reset(),(this._reusableEncoder??null)===null&&(this._reusableEncoder=e))}WaitIdle(){}AllocateBufferId(){let e=this._nextBufferId;return this._nextBufferId=e+1|0,e}ReleaseTexture(e){if(fa(this._textures,e,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLTexture")&&s(e).get_IsExternal()&&(this._externalTextureCount|0)>0){let t=this._externalTextureCount;this._externalTextureCount=t-1|0}re(this._pendingDestroys,s(e).get_Id())}Submit(e,t,r,i){let a,o;if(this._disposed)return new He("The WebGL device has been disposed.");if(!this._imported)return new He("The WebGL module is not loaded.");if(this._lost)return new He(null);if(!be(this._pendingCreates)&&!be(this._pendingDestroys)&&!this._externalTextureCount&&!this._needsTextureReconcile)a=e,o=t;else{this.BuildPrologue(),this.BuildEpilogue();let l=s(this._prologueEncoder).get_CommandLength(),c=s(this._epilogueEncoder).get_CommandLength();if(!l&&!c)a=e,o=t;else{if(o=l+t+c|0,s(this._combinedCommands).length<(o|0)){let f=W.Max$23282dbc94dbd584(1024,s(this._combinedCommands).length);for(;(f|0)<(o|0);)f=f*2|0;let u=R(j(Uint8Array),f,"System.Byte",null);this._combinedCommands=u}a=this._combinedCommands,(l|0)>0&&Ir(s(this._prologueEncoder).get_CommandBuffer(),0,a,0,l),(t|0)>0&&Ir(e,0,a,l,t),(c|0)>0&&Ir(s(this._epilogueEncoder).get_CommandBuffer(),0,a,l+t|0,c)}}switch(uo(this._canvasHandle,a,o,r,i)|0){case 0:return new He(null);case 1:return this.MarkLost(),new He("The WebGL context was lost.");default:return new He("The WebGL command interpreter failed.")}}BuildPrologue(){let e=this._prologueEncoder;s(e).Reset();for(let r=0;r<(be(this._pendingCreates)|0);r++){let i=ot(this._pendingCreates,r);if(!s(i).get_GpuCreated()){let a=s(i).get_Id(),o=i.get_Width(),l=i.get_Height(),c=i.get_Format(),f=i.get_Usage();s(e).CreateTexture(a,o,l,c,f),i.set_GpuCreated(1)}}if(Me(this._pendingCreates),(this._externalTextureCount|0)<=0&&!this._needsTextureReconcile)return;this._needsTextureReconcile=!1;let t=d(de(this._textures));{let r=null;try{for(;pe(t);){let i=me(t);if(!s(i).get_IsDisposed()){if(s(i).get_IsExternal()){let a=s(i).get_Id(),o=i.get_ExternalCanvasHandle(),l=i.get_Width(),c=i.get_Height(),f=i.get_Format(),u=i.get_ExternalFlipY(),m=i.get_ExternalPremultiplyAlpha();s(e).ImportExternalTexture(a,o,l,c,f,u,m),i.set_GpuCreated(1)}else if(!s(i).get_GpuCreated()){let a=s(i).get_Id(),o=i.get_Width(),l=i.get_Height(),c=i.get_Format(),f=i.get_Usage();s(e).CreateTexture(a,o,l,c,f),i.set_GpuCreated(1)}}}}catch(i){throw r=H(i),i}finally{fe(t),r!==null&&q(r)}}}BuildEpilogue(){let e=this._epilogueEncoder;s(e).Reset();for(let t=0;t<(be(this._pendingDestroys)|0);t++){let r=ot(this._pendingDestroys,t);s(e).DestroyTexture(r)}Me(this._pendingDestroys)}HandleContextLost(){!s(this)._disposed&&!this._lost&&n.prototype.MarkLost.call(this)}HandleContextRestored(){if(s(this)._disposed)return;s(this)._lost=!1;let e=d(de(s(this)._textures));{let t=null;try{for(;pe(e);)s(me(e)).set_GpuCreated(0)}catch(r){throw t=H(r),r}finally{fe(e),t!==null&&q(t)}}s(this)._needsTextureReconcile=!0,(0,this.DeviceRestored)?.()}MarkLost(){if(s(this)._lost)return;s(this)._lost=!0,Me(this._pendingCreates),Me(this._pendingDestroys);let e=d(de(s(this)._textures));{let t=null;try{for(;pe(e);)s(me(e)).set_GpuCreated(0)}catch(r){throw t=H(r),r}finally{fe(e),t!==null&&q(t)}}s(this)._needsTextureReconcile=!0,this.OnDeviceLost()}ReleaseWithoutContext(){this._disposed=!0,Pe.Unregister(this._canvasHandle,this)}ThrowIfDisposed(){if(this._disposed)throw s(Sr("WebGLDevice"))}Dispose(){if(this._disposed)return;this._disposed=!0,ca(this._textures),Me(this._pendingCreates),Me(this._pendingDestroys),this._externalTextureCount=0,this._reusableEncoder=null;let e=ie("System.Byte[]",mo);if(this._combinedCommands=e,Pe.Unregister(this._canvasHandle,this),!!this._imported){let t=k(r=>{try{if((()=>{let i=_(r,"System.Exception");return i!==null&&_(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{to(this._canvasHandle)}finally{B(t)}}catch(r){if(L(t,r)!==0)throw r}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Ln=class n{constructor(){y(this,["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17")}$awaiter1=null;$builder=null;$local$device$2=null;$state=0;alpha=!1;antialias=!1;canvasHandle=0;preserveDrawingBuffer=!1;static $copy(e,t){return t??=new n,t.$awaiter1=e.$awaiter1,t.$builder=e.$builder,t.$local$device$2=e.$local$device$2,t.$state=e.$state,t.alpha=e.alpha,t.antialias=e.antialias,t.canvasHandle=e.canvasHandle,t.preserveDrawingBuffer=e.preserveDrawingBuffer,t}$fieldsEqual(e){return!(!$(this.$state,e.$state,"System.Int32")||!$(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")||!$(this.canvasHandle,e.canvasHandle,"System.Int32")||!$(this.alpha,e.alpha,"System.Boolean")||!$(this.antialias,e.antialias,"System.Boolean")||!$(this.preserveDrawingBuffer,e.preserveDrawingBuffer,"System.Boolean")||!$(this.$local$device$2,e.$local$device$2,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice")||!$(this.$awaiter1,e.$awaiter1,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return Z(this.$state,"System.Int32")}MoveNext(){let e,t,r=this.$state;{let i=k(a=>1);try{try{e:{t:{if(!r)break t;if((this.canvasHandle|0)>0){this.$local$device$2=new Nt(this.canvasHandle,0);break t}e=null;break e}{let a=k(o=>{try{if((()=>{let l=_(o,"System.Exception");return l!==null&&_(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=Ct(St(Qa(),1)),!Ut(t)){this.$state=0,this.$awaiter1=t,vt(V(K(this,null,()=>this,u=>{d(u,this)}),"$builder",u=>K(u,"$builder",()=>u.get().$builder,m=>{u.get().$builder=m}),!0),b(()=>t,u=>{t=u}),this,u=>u.MoveNext());return}}else t=this.$awaiter1,this.$awaiter1=null,this.$state=-1;xt(t),s(this.$local$device$2)._imported=!0;let o=this.canvasHandle,l=this.alpha,c=this.antialias,f=this.preserveDrawingBuffer;if(Ja(o,`#version 300 es
precision highp float;
precision highp int;

// GpuQuadInstance\uFF08176 \u5B57\u8282\uFF09\u7684\u5B57\u6BB5\uFF0C\u6309 16 \u5B57\u8282\u6B65\u957F\u4F5C\u4E3A\u5B9E\u4F8B\u5C5E\u6027\uFF08\u6BCF\u5B9E\u4F8B 11 \u4E2A\u56DB\u5143\u7EC4\uFF09
layout(location = 0) in vec4 a_bounds;
layout(location = 1) in vec4 a_shape;
layout(location = 2) in vec4 a_radiiX;
layout(location = 3) in vec4 a_radiiY;
layout(location = 4) in vec4 a_color;
layout(location = 5) in vec4 a_paint0;
layout(location = 6) in vec4 a_paint1;
layout(location = 7) in vec4 a_tex;
layout(location = 8) in vec4 a_clip;
layout(location = 9) in vec4 a_extra;
layout(location = 10) in uvec4 a_kinds;

uniform vec4 u_target; // xy = \u9644\u4EF6\u5DE6\u4E0A\u89D2\u8BBE\u5907\u50CF\u7D20\uFF0Czw = 2 / \u5BBD\u30012 / \u9AD8
uniform float u_flipY; // 1 = \u9ED8\u8BA4\u5E27\u7F13\u51B2\uFF08canvas \u663E\u793A\u9700\u8981 y \u7FFB\u8F6C\uFF09\uFF0C0 = \u7EB9\u7406\uFF08\u5B58\u50A8\u884C\u53F7\u5373\u5DE6\u4E0A\u539F\u70B9\u884C\u53F7\uFF09

flat out vec4 v_shape;
flat out vec4 v_radiiX;
flat out vec4 v_radiiY;
flat out vec4 v_color;
flat out vec4 v_paint0;
flat out vec4 v_paint1;
flat out vec4 v_tex;
flat out vec4 v_clip;
flat out vec4 v_extra;
flat out uvec4 v_kinds;

void main()
{
    float x = ((gl_VertexID & 1) != 0) ? a_bounds.z : a_bounds.x;
    float y = ((gl_VertexID & 2) != 0) ? a_bounds.w : a_bounds.y;
    float ndcY = (y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) ndcY = -ndcY;
    gl_Position = vec4((x - u_target.x) * u_target.z - 1.0, ndcY, 0.0, 1.0);
    v_shape = a_shape;
    v_radiiX = a_radiiX;
    v_radiiY = a_radiiY;
    v_color = a_color;
    v_paint0 = a_paint0;
    v_paint1 = a_paint1;
    v_tex = a_tex;
    v_clip = a_clip;
    v_extra = a_extra;
    v_kinds = a_kinds;
}`,`#version 300 es
// awaui-webgl.js \u6309\u6279\u6B21\u9009\u7528 0\uFF08\u5B8C\u6574\uFF09\u30011\uFF08\u7EAF\u8272\uFF09\u30012\uFF08\u542B\u4F4D\u56FE\uFF09\u30013\uFF08\u6DF7\u5408\uFF09\u3001
// 4\uFF08\u6EE4\u955C\uFF09\u30015\uFF08Src \u56FE\u5C42\u5408\u6210\uFF09\u6216 6\uFF08\u6E10\u53D8\u3001\u65E0\u6DF7\u5408\uFF09\u3002
#define AWAUI_SIMPLE 0
#define AWAUI_BLEND (AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 3)
#define AWAUI_PAINT (AWAUI_BLEND || AWAUI_SIMPLE == 6)
precision highp float;
precision highp int;

struct QuadInstance {
    vec4 bounds;
    vec4 shape;
    vec4 radiiX;
    vec4 radiiY;
    vec4 color;
    vec4 paint0;
    vec4 paint1;
    vec4 tex;
    vec4 clip;
    vec4 extra;
    uvec4 kinds;
};

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;      // \u9644\u4EF6\u7684\u8BBE\u5907\u50CF\u7D20\u5C3A\u5BF8\uFF08\u9644\u4EF6\u7684\u5B58\u50A8\u884C 0 \u5728\u5DE6\u4E0B\uFF09
uniform float u_flipY;          // 1 = \u9ED8\u8BA4\u5E27\u7F13\u51B2\uFF08gl_FragCoord \u662F\u7FFB\u8F6C\u7684\uFF09\uFF0C0 = \u7EB9\u7406
uniform highp sampler2D u_coverage;  // \u69FD\u4F4D 0
#if (AWAUI_SIMPLE >= 1 && AWAUI_SIMPLE <= 3) || AWAUI_SIMPLE == 6
// \u8499\u7248\u4E0E\u79BB\u5C4F\u56FE\u5C42\u90FD\u6765\u81EA\u903B\u8F91\u69FD\u4F4D 0\uFF1B\u672A\u8BFB\u7684\u91C7\u6837\u5668\u4FDD\u7559\u5404\u81EA\u7684\u7EB9\u7406\u683C\u5F0F\u3002
uniform highp sampler2D u_layer;
#else
#define u_layer u_coverage
#endif
uniform highp sampler2D u_lut;       // \u69FD\u4F4D 1
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

flat in vec4 v_shape;
flat in vec4 v_radiiX;
flat in vec4 v_radiiY;
flat in vec4 v_color;
flat in vec4 v_paint0;
flat in vec4 v_paint1;
flat in vec4 v_tex;
flat in vec4 v_clip;
flat in vec4 v_extra;
flat in uvec4 v_kinds;

out vec4 fragColor;

// ---------------------------------------------------------------- \u8986\u76D6\u7387

// \u50CF\u7D20 [p-0.5, p+0.5]\xB2 \u4E0E\u77E9\u5F62 r \u7684\u91CD\u53E0\u9762\u79EF\uFF08\u4E0E\u8F6F\u4EF6\u540E\u7AEF FillRect \u76F8\u540C\uFF09
float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

// \u5355\u4F4D\u50CF\u7D20\u88AB\u534A\u5E73\u9762 { x : n\xB7(x \u2212 c) \u2264 s } \u8986\u76D6\u7684\u7CBE\u786E\u9762\u79EF\uFF1Bn \u4E3A\u5355\u4F4D\u5411\u91CF\uFF0Cs \u4E3A\u50CF\u7D20\u4E2D\u5FC3\u5230\u8FB9\u754C\u7684\u6709\u7B26\u53F7\u8DDD\u79BB\uFF08\u5185\u90E8\u4E3A\u6B63\uFF09
float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);   // \u6307\u5411\u89D2\u5916\u4E3A\u6B63
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    // \u5230\u692D\u5706\u7684\u8FD1\u4F3C\u6709\u7B26\u53F7\u8DDD\u79BB\uFF08\u5706\u65F6\u7CBE\u786E\uFF09\u4E0E\u6CD5\u7EBF
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float applyAliasing(float cov, uint paintBits)
{
    return (paintBits & 256u) != 0u ? (cov >= 0.5 ? 1.0 : 0.0) : cov;
}

// ---------------------------------------------------------------- \u9634\u5F71\uFF08\u89E3\u6790\u9AD8\u65AF\u6A21\u7CCA\uFF09

// Abramowitz\u2013Stegun 7.1.26\uFF0C\u6700\u5927\u8BEF\u5DEE 1.5e-7
float erfApprox(float x)
{
    float a = abs(x);
    float t = 1.0 / (1.0 + 0.3275911 * a);
    float y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * exp(-a * a);
    return x < 0.0 ? -y : y;
}

// \u6807\u51C6\u5DEE sigma \u7684\u9AD8\u65AF\u5206\u5E03\u5728 (-inf, x] \u4E0A\u7684\u79EF\u5206
float gaussCdf(float x, float sigma)
{
    return 0.5 + 0.5 * erfApprox(x * (0.70710678 / sigma));
}

// \u5706\u89D2\u77E9\u5F62\u5728\u9AD8\u5EA6 y \u5904\u7684\u6C34\u5E73\u8303\u56F4
vec2 roundRectSpan(vec4 r, vec4 rx, vec4 ry, float y)
{
    float l = r.x, rr = r.z;
    if (rx.x > 0.0 && ry.x > 0.0 && y < r.y + ry.x) {
        float d = (r.y + ry.x - y) / ry.x;
        l = r.x + rx.x * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.w > 0.0 && ry.w > 0.0 && y > r.w - ry.w) {
        float d = (y - (r.w - ry.w)) / ry.w;
        l = r.x + rx.w * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    if (rx.y > 0.0 && ry.y > 0.0 && y < r.y + ry.y) {
        float d = (r.y + ry.y - y) / ry.y;
        rr = r.z - rx.y * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    } else if (rx.z > 0.0 && ry.z > 0.0 && y > r.w - ry.z) {
        float d = (y - (r.w - ry.z)) / ry.z;
        rr = r.z - rx.z * (1.0 - sqrt(max(0.0, 1.0 - d * d)));
    }
    return vec2(l, rr);
}

// [y0, y1] \u4E0A\u6309 n \u6BB5\u5206\u6BB5\u5E38\u6570\u79EF\u5206\uFF1A\u2211 \u6A2A\u5411\u8986\u76D6(y_k) \xB7 \u7EB5\u5411\u9AD8\u65AF\u6743\u91CD
float blurBand(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p, float y0, float y1, int n)
{
    if (y1 <= y0) return 0.0;
    float step = (y1 - y0) / float(n);
    float sum = 0.0;
    float prev = gaussCdf(p.y - y0, sigma);
    for (int i = 0; i < n; i++) {
        float ya = y0 + step * float(i);
        float yb = ya + step;
        float next = gaussCdf(p.y - yb, sigma);
        vec2 span = roundRectSpan(r, rx, ry, 0.5 * (ya + yb));
        float h = gaussCdf(p.x - span.x, sigma) - gaussCdf(p.x - span.y, sigma);
        sum += h * (prev - next);
        prev = next;
    }
    return sum;
}

// \u5706\u89D2\u77E9\u5F62\u8986\u76D6\u7387\u4E0E\u5404\u5411\u540C\u6027\u9AD8\u65AF\u6838\u7684\u5377\u79EF\uFF1A\u76F4\u8FB9\u90E8\u5206\u5728 y \u65B9\u5411\u7CBE\u786E\u79EF\u5206\uFF0C\u5706\u89D2\u5E26\u6309\u5206\u6BB5\u5E38\u6570\u79EF\u5206
float blurredRoundRect(vec4 r, vec4 rx, vec4 ry, float sigma, vec2 p)
{
    float reach = 4.0 * sigma;
    float y0 = max(r.y, p.y - reach), y1 = min(r.w, p.y + reach);
    if (y1 <= y0) return 0.0;
    // \u79BB\u5DE6\u53F3\u4E24\u4FA7\u7684\u5706\u89D2\u5217\u90FD\u8D85\u8FC7 4\u03C3\uFF1A\u6A2A\u5411\u56E0\u5B50\u6052\u4E3A 1\uFF0C\u53EA\u5269\u7EB5\u5411\u7684\u95ED\u5F0F\u79EF\u5206
    if (p.x - reach > r.x + max(rx.x, rx.w) && p.x + reach < r.z - max(rx.y, rx.z))
        return clamp(gaussCdf(p.y - r.y, sigma) - gaussCdf(p.y - r.w, sigma), 0.0, 1.0);
    float m0 = min(r.y + max(ry.x, ry.y), r.w);
    float m1 = max(r.w - max(ry.z, ry.w), m0);
    float sum = 0.0;
    sum += blurBand(r, rx, ry, sigma, p, y0, min(y1, m0), 12);
    float a = max(y0, m0), b = min(y1, m1);
    if (b > a) {
        float h = gaussCdf(p.x - r.x, sigma) - gaussCdf(p.x - r.z, sigma);
        sum += h * (gaussCdf(p.y - a, sigma) - gaussCdf(p.y - b, sigma));
    }
    sum += blurBand(r, rx, ry, sigma, p, max(y0, m1), y1, 12);
    return clamp(sum, 0.0, 1.0);
}

float shadowShape(QuadInstance q, vec2 p)
{
    float sigma = q.extra.x;
    return sigma < 0.3 ? roundRectCoverage(q.shape, q.radiiX, q.radiiY, p)
                       : blurredRoundRect(q.shape, q.radiiX, q.radiiY, sigma, p);
}

#if AWAUI_PAINT
// ---------------------------------------------------------------- \u753B\u5237

float applySpread(float t, uint spread)
{
    if (spread == 1u) return t - floor(t);
    if (spread == 2u) {
        // GLSL ES 3.00 \u6CA1\u6709 fmod\uFF08ANGLE \u4E5F\u62D2\u7EDD\u5B83\uFF09\uFF1Bmod \u6B63\u597D\u662F d \u4E0A\u7684 [0, d) \u56DE\u7ED5\uFF0C
        // \u4E0E Metal \u7684 fmod \u52A0\u8D1F\u503C\u8865\u507F\u7B49\u4EF7\u3002
        float m = mod(t, 2.0);
        return m > 1.0 ? 2.0 - m : m;
    }
    return clamp(t, 0.0, 1.0);
}

// \u53CC\u70B9\u9525\u5F62\u6E10\u53D8\uFF08QuadPaint.TwoPointConical\uFF09\uFF1A\u53D6 r0 + t\xB7dr \u2265 0 \u7684\u6700\u5927\u6839\uFF1B\u65E0\u89E3\u8FD4\u56DE false\uFF08\u50CF\u7D20\u900F\u660E\uFF09\u3002
// \u4E0D\u7528 NaN \u8868\u793A\u65E0\u89E3\uFF1A\u7740\u8272\u5668\u6309\u5FEB\u901F\u6570\u5B66\u7F16\u8BD1\uFF0CNaN \u7684\u6BD4\u8F83\u4E0E isnan \u4E0D\u53EF\u9760\u3002
bool twoPointConical(vec2 q, vec4 e, float a, out float t)
{
    float b = dot(q, e.xy) + e.z * e.w;
    float c = dot(q, q) - e.z * e.z;
    if (abs(a) < 1e-5) {
        if (b == 0.0) return false;
        t = c / (2.0 * b);
        return e.z + t * e.w >= 0.0;
    }
    float disc = b * b - a * c;
    if (disc < 0.0) return false;
    float sq = sqrt(disc);
    float t1 = (b + sq) / a, t2 = (b - sq) / a;
    float hi = max(t1, t2), lo = min(t1, t2);
    if (e.z + hi * e.w >= 0.0) { t = hi; return true; }
    if (e.z + lo * e.w >= 0.0) { t = lo; return true; }
    return false;
}

vec4 gradientColor(QuadInstance q, vec2 p, uint kind, uint spread, sampler2D lut)
{
    vec3 hp = vec3(p, 1.0);
    float qx = dot(q.paint0.xyz, hp);
    float t;
    if (kind == 1u) {
        t = applySpread(qx, spread);
    } else if (kind == 2u) {
        float qy = dot(q.paint1.xyz, hp);
        t = applySpread(sqrt(qx * qx + qy * qy), spread);
    } else if (kind == 4u) {
        float qy = dot(q.paint1.xyz, hp);
        float tc = 0.0;
        if (!twoPointConical(vec2(qx, qy), q.extra, q.paint1.w, tc)) return vec4(0.0);
        t = applySpread(tc, spread);
    } else {
        float qy = dot(q.paint1.xyz, hp);
        const float twoPi = 6.28318530718;
        // \u540C\u4E0A\uFF1Amod \u628A\u4EFB\u610F\u89D2\u5EA6\u56DE\u7ED5\u5230 [0, 2\u03C0)\uFF0C\u53D6\u4EE3 GLSL ES 3.00 \u4E0D\u63D0\u4F9B\u7684 fmod\u3002
        float a = mod(atan(qy, qx) - q.paint1.w, twoPi);
        t = applySpread((a / twoPi - q.extra.x) * q.extra.y, spread);   // \u8F6C\u6570 \u2192 t\uFF08Extra.xy\uFF0C\u89C1 QuadPaint.Conic\uFF09
    }
    int row = int(q.paint0.w);
    float f = t * 255.0;
    int k = int(f);
    if (k >= 255) return texelFetch(lut, ivec2(255, row), 0);
    if (k < 0) return texelFetch(lut, ivec2(0, row), 0);
    vec4 c0 = texelFetch(lut, ivec2(k, row), 0);
    vec4 c1 = texelFetch(lut, ivec2(k + 1, row), 0);
    return c0 + (c1 - c0) * (f - float(k));
}

#endif

#if AWAUI_SIMPLE != 1
// \u4F4D\u56FE\u91C7\u6837\uFF08QuadPaint.Image\uFF0C\u4E0E\u8F6F\u4EF6\u540E\u7AEF ImageShader \u76F8\u540C\uFF09\uFF1A(u, v) = (paint0\xB7(p,1), paint1\xB7(p,1)) \u4E3A\u7EB9\u7D20\u5750\u6807\uFF1B
// extra = \u7EB9\u7D20\u4E0B\u6807\u7684\u94B3\u5236\u8303\u56F4 (x0, y0, x1, y1)\uFF08\u542B\u4E24\u7AEF\uFF09\uFF1Bmode 0 = \u6700\u8FD1\uFF0C1 = \u53CC\u7EBF\u6027\uFF1Bpaint1.w = \u4E0D\u900F\u660E\u5EA6\u3002
// \u4E0B\u6807\u5148\u5728\u6D6E\u70B9\u57DF\u94B3\u5236\u518D\u8F6C\u6574\u6570\uFF08\u5DE8\u5927\u6216\u8D8A\u754C\u7684\u5750\u6807\u4E5F\u53EA\u4F1A\u8BFB\u5230\u94B3\u5236\u8303\u56F4\u5185\u7684\u7EB9\u7D20\uFF09\u3002
vec4 imageColor(QuadInstance q, vec2 p, uint mode, sampler2D img)
{
    vec3 hp = vec3(p, 1.0);
    vec2 uv = vec2(dot(q.paint0.xyz, hp), dot(q.paint1.xyz, hp));
    vec2 lo = q.extra.xy, hi = q.extra.zw;
    vec4 c;
    if (mode == 0u) {
        c = texelFetch(img, ivec2(clamp(floor(uv), lo, hi)), 0);
    } else {
        vec2 f = uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(img, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(img, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(img, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(img, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        c = top + (bottom - top) * t.y;
    }
    if ((q.kinds.y & 512u) != 0u) c.rgb *= c.a;
    return c * q.paint1.w;
}

#endif

#if AWAUI_BLEND
// ---------------------------------------------------------------- \u6DF7\u5408\uFF08W3C Compositing 1\uFF09

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}


float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l)
{
    return clipColor(c + vec3(l - luminosity(c)));
}

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));   // Hue
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));   // Saturation
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));                                  // Color
    return setLuminosity(cb, luminosity(cs));                                                   // Luminosity
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;                                     // Multiply
        case 7u: b = Cs + Cb - Cs * Cb; break;                           // Screen
        case 8u: b = hardLight(Cb, Cs); break;                           // Overlay
        case 9u: b = min(Cs, Cb); break;                                 // Darken
        case 10u: b = max(Cs, Cb); break;                                // Lighten
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;          // ColorDodge
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;    // ColorBurn
        case 13u: b = hardLight(Cs, Cb); break;                          // HardLight
        case 14u: b = softLight(Cs, Cb); break;                          // SoftLight
        case 15u: b = abs(Cs - Cb); break;                               // Difference
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;                    // Exclusion
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);           // SrcOver
        case 1u: return s;                              // Src
        case 2u: return vec4(0.0);                      // Clear
        case 3u: return d * s.w;                        // DstIn
        case 4u: return d * (1.0 - s.w);                // DstOut
        case 5u: return min(vec4(1.0), s + d);          // Plus
        case 21u: return s * d.w;                       // SrcIn
        case 22u: return s * (1.0 - d.w);               // SrcOut
        case 23u: return s * d.w + d * (1.0 - s.w);     // SrcAtop
        case 24u: return d + s * (1.0 - d.w);           // DstOver
        case 25u: return d * s.w + s * (1.0 - d.w);     // DstAtop
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w); // Xor
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b,
                    sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

#endif

#if AWAUI_SIMPLE == 0 || AWAUI_SIMPLE == 4
// ---------------------------------------------------------------- \u6EE4\u955C\uFF08QuadShape.Filter\uFF0C\u4E0E\u8F6F\u4EF6\u540E\u7AEF\u7684 FilterExecutor \u9010\u6B65\u76F8\u540C\uFF09

vec4 filterRead(sampler2D t, ivec2 c, vec4 valid)
{
    if (c.x < int(valid.x) || c.y < int(valid.y) || c.x >= int(valid.z) || c.y >= int(valid.w)) return vec4(0.0);
    return texelFetch(t, c, 0);
}

// ---------------------------------------------------------------- \u6DB2\u6001\u73BB\u7483\uFF08QuadFilterOp.Glass = 8\uFF0C\u4E0E GlassMath / FilterExecutor.Glass \u9010\u53E5\u76F8\u540C\uFF09

float glassPick(vec4 v, int i) {
    return i == 0 ? v.x : (i == 1 ? v.y : (i == 2 ? v.z : v.w));
}

void glassSdf(QuadInstance q, vec2 u, out float s, out vec2 n) {
    float cx = q.shape.x;
    float cy = q.shape.y;
    float hx = q.shape.z;
    float hy = q.shape.w;
    float wx = u.x - cx;
    float wy = u.y - cy;
    float ax = abs(wx);
    float ay = abs(wy);
    int corner = wy < 0.0 ? (wx < 0.0 ? 0 : 1) : (wx < 0.0 ? 3 : 2);
    float rx = glassPick(q.radiiX, corner);
    float ry = glassPick(q.color, corner);
    float ex = ax - (hx - rx);
    float ey = ay - (hy - ry);
    float d;
    float nax;
    float nay;
    if (ex > 0.0 && ey > 0.0 && rx > 0.0 && ry > 0.0) {
        float kx = ex / rx;
        float ky = ey / ry;
        float k = sqrt(kx * kx + ky * ky);
        float gx = ex / (rx * rx);
        float gy = ey / (ry * ry);
        float gl = sqrt(gx * gx + gy * gy);
        d = (k - 1.0) * k / gl;
        nax = gx / gl;
        nay = gy / gl;
    } else {
        float qx = ax - hx;
        float qy = ay - hy;
        if (qx > qy) { d = qx; nax = 1.0; nay = 0.0; }
        else { d = qy; nax = 0.0; nay = 1.0; }
    }
    n = vec2(wx < 0.0 ? -nax : nax, wy < 0.0 ? -nay : nay);
    s = -d;
}

float glassLens(float x) {
    float a = 1.0 - x;
    float a2 = a * a;
    float a4 = a2 * a2;
    float a6 = a4 * a2;
    float b = 1.0 - a4;
    float b15 = b * sqrt(b);
    float den = b15 + a6;
    if (!(den > 0.0)) return 0.0;
    float sinA = sqrt(a6 / den);
    float cosA = sqrt(b15 / den);
    float sinB = sinA * (1.0 / 1.5);
    float cosB = sqrt(1.0 - sinB * sinB);
    float sinD = sinA * cosB - cosA * sinB;
    float cosD = cosA * cosB + sinA * sinB;
    return sinD / cosD * 0.894427191;
}

vec4 glassFetch(sampler2D t, ivec2 c, ivec2 vmin, ivec2 vmax) {
    if (c.x < vmin.x || c.y < vmin.y || c.x >= vmax.x || c.y >= vmax.y) return vec4(0.0);
    return texelFetch(t, c, 0);
}

vec4 glassBilinear(sampler2D t, vec2 uv, ivec2 vmin, ivec2 vmax) {
    if (vmax.x <= vmin.x || vmax.y <= vmin.y) return vec4(0.0);
    uv = clamp(uv, vec2(vmin), vec2(vmax - ivec2(1)));
    vec2 f = floor(uv);
    ivec2 i0 = ivec2(f);
    vec2 tt = uv - f;
    ivec2 i1 = min(i0 + ivec2(1), vmax - ivec2(1));
    vec4 c00 = texelFetch(t, i0, 0);
    vec4 c10 = texelFetch(t, ivec2(i1.x, i0.y), 0);
    vec4 c01 = texelFetch(t, ivec2(i0.x, i1.y), 0);
    vec4 c11 = texelFetch(t, i1, 0);
    vec4 top = c00 + (c10 - c00) * tt.x;
    vec4 bottom = c01 + (c11 - c01) * tt.x;
    return top + (bottom - top) * tt.y;
}

vec4 glassPass(QuadInstance q, ivec2 ip, sampler2D src) {
    ivec2 off = ivec2(q.tex.xy);
    ivec2 vmin = max(ivec2(q.radiiY.xy), ivec2(0));
    ivec2 vmax = min(ivec2(q.radiiY.zw), textureSize(src, 0));
    float i11 = q.paint0.x;
    float i12 = q.paint0.y;
    float i21 = q.paint0.z;
    float i22 = q.paint0.w;
    vec2 pc = vec2(ip) + 0.5;
    float ux = pc.x * i11 + pc.y * i21 + q.paint1.x;
    float uy = pc.x * i12 + pc.y * i22 + q.paint1.y;
    float s;
    vec2 n;
    glassSdf(q, vec2(ux, uy), s, n);
    if (s < 0.0) return glassFetch(src, ip + off, vmin, vmax);
    vec4 c;
    float bezel = q.paint1.z;
    float disp = q.paint1.w;
    float k = q.extra.x;
    // \u5F27\u9762\u5E26 / \u9AD8\u5149\u5E26\u4E4B\u5916\uFF08\u5E73\u5766\u533A\uFF09\u900F\u955C\u5256\u9762\u4E0E\u9AD8\u5149\u8870\u51CF\u90FD\u4E3A 0\uFF0C\u7ED3\u679C\u6070\u4E3A\u539F\u7EB9\u7D20\uFF1A\u8DF3\u8FC7\u900F\u955C\u4E0E\u4F4D\u79FB\u91C7\u6837
    bool inBezel = bezel > 0.0 && disp != 0.0 && s < bezel;
    bool inBand = q.extra.y > 0.0 && q.extra.z > 0.0 && s < q.extra.z;
    if (!inBezel && !inBand) return glassFetch(src, ip + off, vmin, vmax);
    if (inBezel) {
        float m = disp * glassLens(min(s / bezel, 1.0));
        float dlx = n.x * m;
        float dly = n.y * m;
        vec2 dd = vec2(dlx * q.clip.x + dly * q.clip.z, dlx * q.clip.y + dly * q.clip.w);
        vec2 b = vec2(ip + off);
        vec4 cg = glassBilinear(src, b + dd, vmin, vmax);
        if (k > 0.0) {
            vec4 cr = glassBilinear(src, b + dd * (1.0 - k), vmin, vmax);
            vec4 cb = glassBilinear(src, b + dd * (1.0 + k), vmin, vmax);
            c = vec4(cr.x, cg.y, cb.z, max(max(cr.w, cg.w), cb.w));
        } else {
            c = cg;
        }
    } else {
        c = glassFetch(src, ip + off, vmin, vmax);
    }
    if (inBand) {
        float t = 1.0 - min(s / q.extra.z, 1.0);
        float band = t * t;
        float dt = n.x * q.tex.z + n.y * q.tex.w;
        float lit = dt > 0.0 ? 0.2 + 0.8 * dt * dt : 0.2 + 0.4 * dt * dt;
        float h = min(q.extra.y * band * lit, 1.0);
        c = vec4(c.xyz + (vec3(c.w) - c.xyz) * h, c.w);
    }
    return c;
}


vec4 filterPass(QuadInstance q, vec2 p, ivec2 ip, sampler2D src, sampler2D src2)
{
    uint op = q.kinds.z;
    ivec2 off = ivec2(q.tex.xy);
    if (op == 8u) return glassPass(q, ip, src);
    if (op == 0u) {
        vec4 c = filterRead(src, ip + off, q.radiiY);
        float a = c.w;
        vec4 u = a > 0.0 ? vec4(c.xyz / a, a) : vec4(0.0, 0.0, 0.0, a);
        float nr = clamp(dot(q.paint0, u) + q.extra.x, 0.0, 1.0);
        float ng = clamp(dot(q.paint1, u) + q.extra.y, 0.0, 1.0);
        float nb = clamp(dot(q.shape, u) + q.extra.z, 0.0, 1.0);
        float na = clamp(dot(q.radiiX, u) + q.extra.w, 0.0, 1.0);
        return vec4(nr * na, ng * na, nb * na, na);
    }
    if (op == 1u) {
        int k = int(q.extra.x);
        vec4 acc = vec4(0.0);
        for (int b = 0; b < k; b++)
            for (int a = 0; a < k; a++)
                acc += filterRead(src, ip * k + ivec2(a, b) + off, q.radiiY);
        return acc / float(k * k);
    }
    if (op == 2u || op == 3u) {
        float inv = q.extra.x;
        int r = int(q.extra.y);
        ivec2 axis = op == 2u ? ivec2(1, 0) : ivec2(0, 1);
        ivec2 c = ip + off;
        vec4 acc = vec4(0.0);
        for (int t = r; t >= 1; t--) {
            float w = exp(-float(t * t) * inv);
            acc += w * (filterRead(src, c - axis * t, q.radiiY) + filterRead(src, c + axis * t, q.radiiY));
        }
        acc += filterRead(src, c, q.radiiY);
        return acc * q.extra.z;
    }
    if (op == 4u) {
        float k = q.extra.x;
        vec2 uv = p / k - 0.5;
        vec2 f = floor(uv);
        vec2 t = uv - f;
        ivec2 i0 = ivec2(f) + off;
        vec4 c00 = filterRead(src, i0, q.radiiY);
        vec4 c10 = filterRead(src, i0 + ivec2(1, 0), q.radiiY);
        vec4 c01 = filterRead(src, i0 + ivec2(0, 1), q.radiiY);
        vec4 c11 = filterRead(src, i0 + ivec2(1, 1), q.radiiY);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        return top + (bottom - top) * t.y;
    }
    vec4 c = filterRead(src, ip + off, q.radiiY);
    float s = filterRead(src2, ip + ivec2(q.paint0.xy), q.radiiX).w;
    return c + q.color * (s * (1.0 - c.w));
}

#endif
// ---------------------------------------------------------------- \u7247\u5143

void main()
{
    QuadInstance q;
    q.bounds = vec4(0.0);
    q.shape = v_shape;
    q.radiiX = v_radiiX;
    q.radiiY = v_radiiY;
    q.color = v_color;
    q.paint0 = v_paint0;
    q.paint1 = v_paint1;
    q.tex = v_tex;
    q.clip = v_clip;
    q.extra = v_extra;
    q.kinds = v_kinds;

    // \u7EB9\u7406\u9644\u4EF6\uFF1Agl_FragCoord \u7684\u884C\u53F7\u5C31\u662F\u5DE6\u4E0A\u539F\u70B9\u884C\u53F7\uFF1B\u9ED8\u8BA4\u5E27\u7F13\u51B2\u9700\u8981\u7FFB\u8F6C\uFF08canvas \u81EA\u4E0B\u800C\u4E0A\u5408\u6210\uFF09\u3002
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));
#if AWAUI_SIMPLE == 4
    fragColor = filterPass(q, p, ip, u_coverage, u_lut);
#else
    uint shape = q.kinds.x;
    uint paintBits = q.kinds.y;
    float cov = 1.0;
    vec4 src;

#if !AWAUI_SIMPLE
    if (shape == 7u) {
        fragColor = filterPass(q, p, ip, u_coverage, u_lut);
        return;
    }
#endif
#if AWAUI_SIMPLE == 5
    src = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0);
    cov = q.color.x;
#else
    if (shape == 4u) {
        src = texelFetch(u_layer, ip + ivec2(q.tex.xy), 0);
        cov = q.color.x;
    } else {
        switch (shape) {
            case 0u: cov = rectCoverage(q.shape, p); break;
            case 1u:
            case 2u: {
                float outer = roundRectCoverage(q.shape, q.radiiX, q.radiiY, p);
                if (shape == 2u) {
                    float lw = q.tex.x - q.shape.x, lh = q.tex.y - q.shape.y;
                    vec4 irx = max(q.radiiX - lw, 0.0), iry = max(q.radiiY - lh, 0.0);
                    float inner = (q.tex.z > q.tex.x && q.tex.w > q.tex.y) ? roundRectCoverage(q.tex, irx, iry, p) : 0.0;
                    outer = clamp(outer - inner, 0.0, 1.0);
                }
                cov = applyAliasing(outer, paintBits);
                break;
            }
            case 3u: cov = texelFetch(u_coverage, ip + ivec2(q.tex.xy), 0).r; break;
            default: {
                // \u5185\u3001\u5916\u9634\u5F71\u5171\u7528\u4E00\u6B21\u6A21\u7CCA\u8C03\u7528\uFF0C\u51CF\u5C11\u9A71\u52A8\u5C55\u5F00\u7684\u4EE3\u7801\u3002\u5B8C\u5168\u906E\u6321\u65F6\u8DF3\u8FC7\u3002
                bool outside = shape == 5u;
                float box = roundRectCoverage(q.paint0, q.paint1, q.tex, p);
                if (outside ? box >= 1.0 : box <= 0.0) cov = 0.0;
                else {
                    float shadow = shadowShape(q, p);
                    cov = outside ? shadow * (1.0 - box) : (1.0 - shadow) * box;
                }
                break;
            }
        }
        src = q.color;
#if AWAUI_SIMPLE != 1
        uint paint = paintBits & 15u;
        if (paint == 5u) src = imageColor(q, p, (paintBits >> 4) & 15u, u_lut);
#if AWAUI_PAINT
        else if (paint != 0u) src = gradientColor(q, p, paint, (paintBits >> 4) & 15u, u_lut);
#endif
#endif
    }
#endif
    if (q.clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(q.clip.xy), 0).r;
    if (q.clip.w != 0.0) {
        int idx = int(q.clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

#if AWAUI_SIMPLE == 5
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    fragColor = d + (src - d) * cov;
#elif !AWAUI_BLEND
    fragColor = src * cov;
#else
    uint blend = q.kinds.w;
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
#endif
#endif
}`,!!l,!!c,!!f,`#version 300 es
precision highp float;
precision highp int;

// GpuPerspectiveQuadInstance\uFF08128 \u5B57\u8282\uFF09\u7684\u5B57\u6BB5\uFF0C\u6309 16 \u5B57\u8282\u6B65\u957F\u4F5C\u4E3A\u5B9E\u4F8B\u5C5E\u6027\uFF08\u6BCF\u5B9E\u4F8B 8 \u4E2A vec4\uFF09
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_v3;
layout(location = 4) in vec4 a_vCoord;
layout(location = 5) in vec4 a_texClamp;
layout(location = 6) in vec4 a_clip;
layout(location = 7) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec2 v_uv;
out vec2 v_edge;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID & 3;
    vec4 v;
    float vv;
    vec2 edge;
    if (vid == 0) {
        v = a_v0;
        vv = a_vCoord.x;
        edge = vec2(0.0, 0.0);
    } else if (vid == 1) {
        v = a_v1;
        vv = a_vCoord.y;
        edge = vec2(1.0, 0.0);
    } else if (vid == 2) {
        v = a_v2;
        vv = a_vCoord.z;
        edge = vec2(0.0, 1.0);
    } else {
        v = a_v3;
        vv = a_vCoord.w;
        edge = vec2(1.0, 1.0);
    }
    float w = max(v.w, 1e-6);
    float clipX = (v.x - u_target.x * w) * u_target.z - w;
    float clipY = (v.y - u_target.y * w) * u_target.w - w;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, w);
    v_uv = vec2(v.z, vv);
    v_edge = edge;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,`#version 300 es
precision highp float;
precision highp int;

uniform vec4 u_target;
uniform vec4 u_dst;
uniform vec2 u_targetSize;
uniform float u_flipY;
uniform highp sampler2D u_coverage;  // \u69FD\u4F4D 0
uniform highp sampler2D u_clip;      // \u69FD\u4F4D 2
uniform highp sampler2D u_dstTex;    // \u69FD\u4F4D 3
uniform highp sampler2D u_clips;     // \u69FD\u4F4D 4\uFF1AGpuClipShape \u6570\u7EC4\uFF084 \xD7 N \u7684 RGBA32F\uFF09

in vec2 v_uv;
in vec2 v_edge;
flat in vec4 v_texClamp;
flat in vec4 v_clip;
flat in vec4 v_params;

out vec4 fragColor;

float rectCoverage(vec4 r, vec2 p)
{
    vec2 lo = max(p - 0.5, r.xy);
    vec2 hi = min(p + 0.5, r.zw);
    vec2 o = max(hi - lo, 0.0);
    return o.x * o.y;
}

float halfPlaneCoverage(vec2 n, float s)
{
    float a = max(abs(n.x), abs(n.y));
    float b = min(abs(n.x), abs(n.y));
    float h = 0.5 * (a + b);
    if (s >= h) return 1.0;
    if (s <= -h) return 0.0;
    float k = 0.5 * (a - b);
    if (abs(s) <= k || b < 1e-6) return clamp(0.5 + s / max(a, 1e-6), 0.0, 1.0);
    float t = h - abs(s);
    float corner = t * t / (2.0 * a * b);
    return s > 0.0 ? 1.0 - corner : corner;
}

vec2 cornerRadius(vec4 r, vec4 rx, vec4 ry, vec2 p, out bool left, out bool top)
{
    left = p.x < (r.x + r.z) * 0.5;
    top = p.y < (r.y + r.w) * 0.5;
    if (top) return left ? vec2(rx.x, ry.x) : vec2(rx.y, ry.y);
    return left ? vec2(rx.w, ry.w) : vec2(rx.z, ry.z);
}

float roundRectCoverage(vec4 r, vec4 rx, vec4 ry, vec2 p)
{
    float base = rectCoverage(r, p);
    if (base <= 0.0) return 0.0;
    bool left, top;
    vec2 rad = cornerRadius(r, rx, ry, p, left, top);
    if (rad.x <= 0.0 || rad.y <= 0.0) return base;
    vec2 c = vec2(left ? r.x + rad.x : r.z - rad.x, top ? r.y + rad.y : r.w - rad.y);
    vec2 o = p - c;
    o = vec2(left ? -o.x : o.x, top ? -o.y : o.y);
    if (o.x <= 0.0 || o.y <= 0.0) return base;
    vec2 g = o / (rad * rad);
    float k1 = length(o / rad);
    float k2 = length(g);
    if (k2 <= 0.0) return base;
    float dist = k1 * (k1 - 1.0) / k2;
    vec2 n = g / k2;
    return min(base, halfPlaneCoverage(n, -dist));
}

float hardLight(float cs, float cb) { return cs <= 0.5 ? cb * 2.0 * cs : cb + (2.0 * cs - 1.0) - cb * (2.0 * cs - 1.0); }

float softLight(float cs, float cb)
{
    if (cs <= 0.5) return cb - (1.0 - 2.0 * cs) * cb * (1.0 - cb);
    float d = cb <= 0.25 ? ((16.0 * cb - 12.0) * cb + 4.0) * cb : sqrt(cb);
    return cb + (2.0 * cs - 1.0) * (d - cb);
}

float luminosity(vec3 c) { return 0.3 * c.x + 0.59 * c.y + 0.11 * c.z; }
float saturation(vec3 c) { return max(c.x, max(c.y, c.z)) - min(c.x, min(c.y, c.z)); }

vec3 clipColor(vec3 c)
{
    float l = luminosity(c);
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (n < 0.0) c = vec3(l) + (c - vec3(l)) * (l / (l - n));
    if (x > 1.0) c = vec3(l) + (c - vec3(l)) * ((1.0 - l) / (x - l));
    return c;
}

vec3 setLuminosity(vec3 c, float l) { return clipColor(c + vec3(l - luminosity(c))); }

vec3 setSaturation(vec3 c, float s)
{
    float n = min(c.x, min(c.y, c.z));
    float x = max(c.x, max(c.y, c.z));
    if (!(x > n)) return vec3(0.0);
    float k = s / (x - n);
    return vec3(c.x == n ? 0.0 : (c.x == x ? s : (c.x - n) * k),
                c.y == n ? 0.0 : (c.y == x ? s : (c.y - n) * k),
                c.z == n ? 0.0 : (c.z == x ? s : (c.z - n) * k));
}

vec3 nonSeparable(vec3 cs, vec3 cb, uint mode)
{
    if (mode == 17u) return setLuminosity(setSaturation(cs, saturation(cb)), luminosity(cb));
    if (mode == 18u) return setLuminosity(setSaturation(cb, saturation(cs)), luminosity(cb));
    if (mode == 19u) return setLuminosity(cs, luminosity(cb));
    return setLuminosity(cb, luminosity(cs));
}

float blendChannel(float cs, float cb, float sa, float da, uint mode)
{
    float Cs = sa > 0.0 ? cs / sa : 0.0;
    float Cb = da > 0.0 ? cb / da : 0.0;
    float b;
    switch (mode) {
        case 6u: b = Cs * Cb; break;
        case 7u: b = Cs + Cb - Cs * Cb; break;
        case 8u: b = hardLight(Cb, Cs); break;
        case 9u: b = min(Cs, Cb); break;
        case 10u: b = max(Cs, Cb); break;
        case 11u: b = Cb <= 0.0 ? 0.0 : (Cs >= 1.0 ? 1.0 : min(1.0, Cb / (1.0 - Cs))); break;
        case 12u: b = Cb >= 1.0 ? 1.0 : (Cs <= 0.0 ? 0.0 : 1.0 - min(1.0, (1.0 - Cb) / Cs)); break;
        case 13u: b = hardLight(Cs, Cb); break;
        case 14u: b = softLight(Cs, Cb); break;
        case 15u: b = abs(Cs - Cb); break;
        case 16u: b = Cs + Cb - 2.0 * Cs * Cb; break;
        default: b = Cs; break;
    }
    return cs * (1.0 - da) + cb * (1.0 - sa) + sa * da * b;
}

vec4 blendModes(vec4 s, vec4 d, uint mode)
{
    switch (mode) {
        case 0u: return s + d * (1.0 - s.w);
        case 1u: return s;
        case 2u: return vec4(0.0);
        case 3u: return d * s.w;
        case 4u: return d * (1.0 - s.w);
        case 5u: return min(vec4(1.0), s + d);
        case 21u: return s * d.w;
        case 22u: return s * (1.0 - d.w);
        case 23u: return s * d.w + d * (1.0 - s.w);
        case 24u: return d + s * (1.0 - d.w);
        case 25u: return d * s.w + s * (1.0 - d.w);
        case 26u: return s * (1.0 - d.w) + d * (1.0 - s.w);
        default: break;
    }
    float sa = s.w, da = d.w;
    if (mode >= 17u && mode <= 20u) {
        vec3 Cs = vec3(sa > 0.0 ? s.x / sa : 0.0, sa > 0.0 ? s.y / sa : 0.0, sa > 0.0 ? s.z / sa : 0.0);
        vec3 Cb = vec3(da > 0.0 ? d.x / da : 0.0, da > 0.0 ? d.y / da : 0.0, da > 0.0 ? d.z / da : 0.0);
        vec3 b = nonSeparable(Cs, Cb, mode);
        return vec4(s.xyz * (1.0 - da) + d.xyz * (1.0 - sa) + (sa * da) * b, sa + da - sa * da);
    }
    return vec4(blendChannel(s.x, d.x, sa, da, mode),
                blendChannel(s.y, d.y, sa, da, mode),
                blendChannel(s.z, d.z, sa, da, mode),
                sa + da - sa * da);
}

void main()
{
    float fy = u_flipY != 0.0 ? u_targetSize.y - gl_FragCoord.y : gl_FragCoord.y;
    vec2 p = u_target.xy + vec2(gl_FragCoord.x, fy);
    ivec2 ip = ivec2(floor(p));

    vec2 lo = v_texClamp.xy, hi = v_texClamp.zw;
    uint flags = uint(v_params.z + 0.5);
    vec4 src;
    if ((flags & 1u) == 0u) {
        src = texelFetch(u_coverage, ivec2(clamp(floor(v_uv), lo, hi)), 0);
    } else {
        vec2 f = v_uv - 0.5;
        vec2 i0 = floor(f);
        vec2 t = clamp(f - i0, 0.0, 1.0);
        ivec2 a = ivec2(clamp(i0, lo, hi));
        ivec2 b = ivec2(clamp(i0 + 1.0, lo, hi));
        vec4 c00 = texelFetch(u_coverage, ivec2(a.x, a.y), 0);
        vec4 c10 = texelFetch(u_coverage, ivec2(b.x, a.y), 0);
        vec4 c01 = texelFetch(u_coverage, ivec2(a.x, b.y), 0);
        vec4 c11 = texelFetch(u_coverage, ivec2(b.x, b.y), 0);
        vec4 top = c00 + (c10 - c00) * t.x;
        vec4 bottom = c01 + (c11 - c01) * t.x;
        src = top + (bottom - top) * t.y;
    }
    if ((flags & 2u) != 0u) {
        src.rgb *= src.a;
    }

    float cov = v_params.x;
    if (v_params.w != 0.0) {
        vec2 edgeDist = min(v_edge, vec2(1.0) - v_edge);
        vec2 fw = max(fwidth(v_edge), vec2(1e-6));
        vec2 ea = clamp(edgeDist / fw + 0.5, 0.0, 1.0);
        cov *= ea.x * ea.y;
    }

    if (v_clip.z != 0.0) cov *= texelFetch(u_clip, ip + ivec2(v_clip.xy), 0).r;
    if (v_clip.w != 0.0) {
        int idx = int(v_clip.w) - 1;
        vec4 cRect = texelFetch(u_clips, ivec2(0, idx), 0);
        vec4 cRadiiX = texelFetch(u_clips, ivec2(1, idx), 0);
        vec4 cRadiiY = texelFetch(u_clips, ivec2(2, idx), 0);
        vec4 cFlags = texelFetch(u_clips, ivec2(3, idx), 0);
        float cc = roundRectCoverage(cRect, cRadiiX, cRadiiY, p);
        cov *= cFlags.x != 0.0 ? (cc >= 0.5 ? 1.0 : 0.0) : cc;
    }

    uint blend = uint(v_params.y + 0.5);
    if (blend == 0u) {
        fragColor = src * cov;
        return;
    }
    vec4 d = texelFetch(u_dstTex, ip - ivec2(u_dst.xy), 0);
    vec4 r = blendModes(src, d, blend - 1u);
    fragColor = d + (r - d) * cov;
}`)){let u=this.canvasHandle,m=qe.get_TriangleMeshFragmentSource(),g=(no(u,`#version 300 es
precision highp float;
precision highp int;

// GpuTriangleInstance\uFF08144 \u5B57\u8282\uFF09\u7684\u5B57\u6BB5\uFF0C\u6309 16 \u5B57\u8282\u6B65\u957F\u4F5C\u4E3A\u5B9E\u4F8B\u5C5E\u6027\uFF08\u6BCF\u5B9E\u4F8B 9 \u4E2A vec4\uFF0C#324\uFF09
layout(location = 0) in vec4 a_v0;
layout(location = 1) in vec4 a_v1;
layout(location = 2) in vec4 a_v2;
layout(location = 3) in vec4 a_c0;
layout(location = 4) in vec4 a_c1;
layout(location = 5) in vec4 a_c2;
layout(location = 6) in vec4 a_texClamp;
layout(location = 7) in vec4 a_clip;
layout(location = 8) in vec4 a_params;

uniform vec4 u_target;
uniform float u_flipY;

out vec4 v_color;
out vec2 v_uv;
flat out vec4 v_texClamp;
flat out vec4 v_clip;
flat out vec4 v_params;

void main()
{
    int vid = gl_VertexID;
    vec4 v;
    vec4 c;
    if (vid == 0) { v = a_v0; c = a_c0; }
    else if (vid == 1) { v = a_v1; c = a_c1; }
    else { v = a_v2; c = a_c2; }
    float clipX = (v.x - u_target.x) * u_target.z - 1.0;
    float clipY = (v.y - u_target.y) * u_target.w - 1.0;
    if (u_flipY != 0.0) clipY = -clipY;
    gl_Position = vec4(clipX, clipY, 0.0, 1.0);
    v_color = c;
    v_uv = v.zw;
    v_texClamp = a_texClamp;
    v_clip = a_clip;
    v_params = a_params;
}`,m)|0)!==0?1:0,p=eo(this.canvasHandle),h=this.$local$device$2,w=new rn((p|0)<=0?4096:p,0,0,0,0,1,0,0);w.set_SupportsTriangleMesh(g),s(h)._capabilities=w,e=this.$local$device$2}else s(this.$local$device$2).ReleaseWithoutContext(),e=null}finally{B(a)}}catch(o){if(L(a,o)===0)s(this.$local$device$2).ReleaseWithoutContext(),e=null;else throw o}}}}finally{B(i)}}catch(a){if(L(i,a)===1){let l=a;this.$state=-2,this.$local$device$2=null,Pt(this.$builder,l);return}else throw a}}this.$state=-2,this.$local$device$2=null,Rt(this.$builder,e)}};A(new URL("./AwAUI/Rhi/WebGL/WebGLDevice.js",import.meta.url).href,[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice",Nt.prototype,null,[],!1],["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice/<TryCreateAsync>d__17",Ln.prototype,Ln.$copy,[],!1]],[],[],["../../Render/Rhi/GpuDevice.js","./Interop/WebGLCallbacks.js","./WebGLCommandList.js","./WebGLEncoder.js","./WebGLResources.js","./WebGLShaderSources.js","./WebGLSwapchain.js"],null);function mo(n){return R(j(Uint8Array),n,"System.Byte",null)}var Pe=class n{static $storages_devices=null;static get s_devices(){return n.$ensureInitialized(),n.$storages_devices}static set s_devices(e){n.$ensureInitialized(),n.$storages_devices=e}static $storages_gate=null;static get s_gate(){return n.$ensureInitialized(),n.$storages_gate}static set s_gate(e){n.$ensureInitialized(),n.$storages_gate=e}static Register(e,t){let r=n.s_gate;De(r);{let i=null;try{tn(n.s_devices,e,t,"System.Int32")}catch(a){throw i=H(a),a}finally{Ge(r),i!==null&&q(i)}}}static Unregister(e,t){let r,i=n.s_gate;De(i);{let a=null;try{se(n.s_devices,e,b(()=>r,o=>{r=o}),null,"System.Int32")&&r===t&&en(n.s_devices,e,"System.Int32")}catch(o){throw a=H(o),o}finally{Ge(i),a!==null&&q(a)}}}static OnContextLost(e){let t,r=n.s_gate;De(r);{let i=null;try{se(n.s_devices,e,b(()=>t,a=>{t=a}),null,"System.Int32")}catch(a){throw i=H(a),a}finally{Ge(r),i!==null&&q(i)}}(t??null)!==null&&Nt.prototype.HandleContextLost.call(t)}static OnContextRestored(e){let t,r=n.s_gate;De(r);{let i=null;try{se(n.s_devices,e,b(()=>t,a=>{t=a}),null,"System.Int32")}catch(a){throw i=H(a),a}finally{Ge(r),i!==null&&q(i)}}(t??null)!==null&&Nt.prototype.HandleContextRestored.call(t)}};A(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,[],[],[["[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",Pe,[["s_devices","$storages_devices",!1],["s_gate","$storages_gate",!1]]]],["../WebGLDevice.js"],()=>{Pe.$ensureInitialized=()=>{Pe.$ensureInitialized=()=>{};try{Fe(new URL("./AwAUI/Rhi/WebGL/Interop/WebGLCallbacks.js",import.meta.url).href,"[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",()=>{Pe.s_gate=Fa(),Pe.s_devices=Jt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.WebGLDevice>")})}catch(n){let e=Ne("[AwAUI.Rhi.WebGL]AwAUI.Rhi.WebGL.Interop.WebGLCallbacks",n);throw Pe.$ensureInitialized=()=>{throw e},e}}});var rl,il,al,Ii=new Map([["projects",()=>import("./page-projects-AINODFYE.js").then(n=>{({ProjectsPage:rl}=n)})],["schedule",()=>import("./page-schedule-KGPTEU3G.js").then(n=>{({SchedulePage:il}=n)})],["settings",()=>import("./page-settings-SSG6XMWS.js").then(n=>{({SettingsPage:al}=n)})]]);function po(){return Ka.get_Current()?.get_Lifetime()?.get_MainView()?.get_ActivePageId()}function go(){let n=po(),e=Ii.get(n);if(e)return e().then(()=>{Ii.delete(n)},t=>({id:n,error:t}))}function ho(n){if(!n||n.id!==po())return!1;if(!document.getElementById("page-load-error")){console.error("Failed to load "+n.id,n.error);let e=document.createElement("dialog");e.id="page-load-error",e.setAttribute("role","alertdialog"),e.setAttribute("aria-label","Page unavailable");let t=document.createElement("button");t.textContent="Reload",t.addEventListener("click",()=>location.reload()),e.append("Could not load this page. Check your connection and try again. ",t),e.addEventListener("cancel",r=>r.preventDefault()),document.body.append(e),e.showModal()}return!0}var Ei=0,ol=1,_o=2,yo=3,sl=4,ll=5,cl=0,$o=1,ul=2,fl=0,dl=1,Ci=2,ml=3,pl=1,gl=2,hl=4,_l=8,yl=-1,$l=-2,bl=1,Al=2,bo=3,Ao=4,Gr="",Li=`
`,lf=16*1024*1024,wo=1,Lr=0,wl=1,Dr=2,Ro=3,vl=4,Sl=5;var Ui=7,Pi=8;var Il=1,vo=2,D=null,Y=new Map,To=globalThis.__awauiCanvases??(globalThis.__awauiCanvases=new Map);var So=!1,kr=null,xi=null,Ri=new Map,ko=0;var Ti=!1,ln=null,mt=null;async function Bo(){D=await import("./callbacks-ORB6BCXD.js"),mt=new AbortController,ln=new MessageChannel,ln.port1.onmessage=()=>{Ti=!1,D.Drain()},ln.port1.unref?.(),ln.port2.unref?.(),El()}function ki(){try{return typeof document.hasFocus=="function"?!!document.hasFocus():!0}catch{return!0}}function El(){if(typeof document>"u")return;let n={signal:mt.signal},e=r=>{for(let i of Y.values())D.OnActivation(i.handle,r)},t=r=>{for(let i of Y.values())D.OnLifecycle(i.handle,r)};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("focus",()=>{e(!0),t(bl)},n),globalThis.addEventListener("blur",()=>{e(!1),t(Al)},n),globalThis.addEventListener("pagehide",()=>{e(!1),t(bo)},n),globalThis.addEventListener("pageshow",()=>{e(ki()),t(Ao)},n)),document.addEventListener("visibilitychange",()=>{let r=document.visibilityState!=="hidden";for(let i of Y.values())Qo(i);e(r&&ki()),t(r?Ao:bo)},n),document.addEventListener("fullscreenchange",()=>{let r=!!document.fullscreenElement;for(let i of Y.values())D.OnFullscreen(i.handle,r)},n)}function Di(){Ti||!ln||(Ti=!0,ln.port2.postMessage(0))}function Lo(){return performance.now()}var zt=n=>(n.shiftKey?1:0)|(n.ctrlKey?2:0)|(n.altKey?4:0)|(n.metaKey?8:0)|(typeof n.getModifierState=="function"&&n.getModifierState("AltGraph")?16:0),Cl=n=>n==="touch"?1:n==="pen"?2:0;function Do(n,e,t,r){let i=document.getElementById(e);if(!i||String(i.tagName).toUpperCase()!=="CANVAS")return null;for(let g of Y.values())if(g.canvas===i)return Float64Array.of(yl);let a=null;if(!((r&_l)!==0)){try{a=i.getContext("2d",{alpha:!!t})}catch{}if(!a)return Float64Array.of($l)}let l=a&&typeof a.getContextAttributes=="function"?a.getContextAttributes().alpha!==!1:!!t,c=new AbortController,f=c.signal,u={handle:n,canvas:i,ctx:a,abort:c,input:null,raf:0,image:null,imageBuffer:null,imagePtr:0,cssWidth:0,cssHeight:0,dpr:globalThis.devicePixelRatio||1,deviceWidth:NaN,deviceHeight:NaN,pageVisible:document.visibilityState!=="hidden",intersecting:!0,visible:!0,composing:!1,resetting:!1,afterReset:!1,caret:{x:0,y:0,w:1,h:16},textInput:{enabled:!1,mode:"text",lang:null,enterKeyHint:null},resizeObserver:null,intersectionObserver:null,dprQuery:null,a11y:null,nativeOverlay:null};Y.set(n,u),To.set(n,i),i.style.touchAction="none",i.style.userSelect="none",i.style.webkitUserSelect="none",i.style.webkitTapHighlightColor="transparent",i.style.outline="none",u.input=Bl(u,f),Wi(u),Ul(u,r,f),kl(u,f),xl(u),r&hl&&typeof IntersectionObserver=="function"&&(u.intersectionObserver=new IntersectionObserver(g=>{let p=g[g.length-1];u.intersecting=!!p.isIntersecting,Qo(u)}),u.intersectionObserver.observe(i)),r&pl&&i.addEventListener("contextmenu",g=>g.preventDefault(),{signal:f});let m=i.getBoundingClientRect();return u.rect={left:m.left,top:m.top,width:m.width,height:m.height},u.cssWidth=m.width,u.cssHeight=m.height,u.visible=u.pageVisible,Float64Array.of(u.cssWidth,u.cssHeight,u.dpr,NaN,NaN,l?1:0,u.visible?1:0)}function Go(n,e){let t=Y.get(n);t&&(Y.delete(n),To.delete(n),os(t),Wl(t),t.raf&&cancelAnimationFrame(t.raf),t.abort.abort(),t.resizeObserver?.disconnect(),t.intersectionObserver?.disconnect(),t.dprQuery?.removeEventListener("change",t.dprListener),t.input.remove(),t.image=null,e&&t.canvas.remove())}function Fr(n){let e=Y.get(n);!e||e.raf||(e.raf=requestAnimationFrame(t=>{let r=go();if(r){let i=e.raf;r.then(a=>{Y.get(n)!==e||e.raf!==i||(e.raf=0,ho(a)||Fr(n))});return}e.raf=0,e.inFrame=!0;try{D.OnFrame(n,t)}finally{e.inFrame=!1,e.inputRect=null}}))}function Gi(n){let e=Y.get(n);!e||!e.raf||(cancelAnimationFrame(e.raf),e.raf=0)}function Fo(n,e,t,r){let i=Y.get(n);if(!i||!i.ctx)return 0;let a=performance.now();if(!(e instanceof Uint8Array)||e.length<t*r*4)throw new RangeError("Invalid RGBA frame");let{buffer:o,byteOffset:l}=e;(i.image===null||i.imageBuffer!==o||i.imagePtr!==l||i.image.width!==t||i.image.height!==r)&&(i.image=new ImageData(new Uint8ClampedArray(o,l,t*r*4),t,r),i.imageBuffer=o,i.imagePtr=l);let c=i.canvas;return c.width!==t&&(c.width=t),c.height!==r&&(c.height=r),i.ctx.putImageData(i.image,0,0),performance.now()-a}function Oo(n,e){let t=Y.get(n);t&&(t.canvas.style.cursor=e)}function Mo(n,e){let t=Y.get(n);if(!t)return!1;if(t.ctx)return!0;try{t.ctx=t.canvas.getContext("2d",{alpha:!!e})}catch{t.ctx=null}return!!t.ctx}function Wo(){return ki()}function No(){try{return!!document.fullscreenElement}catch{return!1}}function zo(n){let e=Y.get(n);if(e){Fi(e);try{typeof globalThis.focus=="function"&&globalThis.focus()}catch{}}}function Ho(n){if(!Y.has(n)||typeof document.createElement!="function")return new Float64Array(4);let e=null;try{e=document.createElement("div");let t=e.style;t.position="fixed",t.left="0",t.top="0",t.width="0",t.height="0",t.visibility="hidden",t.pointerEvents="none",t.paddingTop="env(safe-area-inset-top)",t.paddingRight="env(safe-area-inset-right)",t.paddingBottom="env(safe-area-inset-bottom)",t.paddingLeft="env(safe-area-inset-left)",document.body.appendChild(e);let r=getComputedStyle(e),i=a=>{let o=parseFloat(r[a]);return Number.isFinite(o)?Math.max(0,o):0};return Float64Array.of(i("paddingLeft"),i("paddingTop"),i("paddingRight"),i("paddingBottom"))}catch{return new Float64Array(4)}finally{e&&e.remove()}}function qo(){try{let n=globalThis.screen;if(!n)return"";let e=Number(n.width)||0,t=Number(n.height)||0,r=Number(n.availWidth)||e,i=Number(n.availHeight)||t,a=Number.isFinite(n.availLeft)?n.availLeft:0,o=Number.isFinite(n.availTop)?n.availTop:0,l=Number(globalThis.devicePixelRatio)||1;return[n.orientation&&n.orientation.type?String(n.orientation.type):"",e,t,r,i,a,o,l].join("|")}catch{return""}}function jo(){if(So||typeof document>"u")return;So=!0;let n=()=>{D.OnScreensChanged()};if(typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",n,{signal:mt?.signal}),globalThis.addEventListener("orientationchange",n,{signal:mt?.signal})),typeof globalThis.matchMedia=="function"){let e=()=>{kr&&kr.removeEventListener("change",xi);let t=Number(globalThis.devicePixelRatio)||1;kr=globalThis.matchMedia(`(resolution: ${t}dppx)`),xi=()=>{n(),e()},kr.addEventListener("change",xi,{signal:mt?.signal})};e()}}var Io=null,je=null;function Ve(n){try{return typeof globalThis.matchMedia=="function"?globalThis.matchMedia(n):null}catch{return null}}function cn(n,e){n&&typeof n.addEventListener=="function"&&n.addEventListener("change",e,{signal:mt?.signal})}function Vo(){let n=Ve("(prefers-color-scheme: dark)"),e=Ve("(prefers-reduced-motion: reduce)");return Io||(Io={dark:n,reduced:e},cn(n,()=>{try{D.OnPreference(0,!!n.matches)}catch{}}),cn(e,()=>{try{D.OnPreference(1,!!e.matches)}catch{}})),Float64Array.of(n&&n.matches?1:0,e&&e.matches?1:0)}function Ko(){let n=je?je.forced:Ve("(forced-colors: active)"),e=je?je.contrast:Ve("(prefers-contrast: more)"),t=je?je.pointer:Ve("(pointer: coarse)"),r=je?je.anyPointer:Ve("(any-pointer: coarse)"),i=!!(n&&n.matches||e&&e.matches),a=!!(t&&t.matches),o=!!(r&&r.matches),l=!1,c="";try{let f=globalThis.CSS;if(f&&typeof f.supports=="function"&&f.supports("color","AccentColor")&&typeof globalThis.getComputedStyle=="function"&&typeof document.createElement=="function"){let u=document.createElement("div");u.style.color="AccentColor",u.style.display="none",document.body.appendChild(u);try{c=globalThis.getComputedStyle(u).color||""}finally{u.remove()}l=c.length>0}}catch{l=!1,c=""}return`${i?1:0}|${l?1:0}|${c}|${a?1:0}|${o?1:0}`}function Yo(){return Ko()}function Xo(){if(!je){let n=Ve("(forced-colors: active)"),e=Ve("(prefers-contrast: more)"),t=Ve("(pointer: coarse)"),r=Ve("(any-pointer: coarse)");je={forced:n,contrast:e,pointer:t,anyPointer:r};let i=()=>{try{D.OnPlatformSettingsChanged()}catch{}};cn(n,i),cn(e,i),cn(t,i),cn(r,i)}return Ko()}function Dn(n){let e=n.canvas.getBoundingClientRect();return n.rect={left:e.left,top:e.top,width:e.width,height:e.height},n.rect}function xl(n){let e=()=>D.OnResize(n.handle,n.cssWidth,n.cssHeight,n.dpr,n.deviceWidth,n.deviceHeight);if(typeof ResizeObserver=="function"){n.resizeObserver=new ResizeObserver(r=>{let i=r[r.length-1],a=i.contentBoxSize&&i.contentBoxSize[0];n.cssWidth=a?a.inlineSize:i.contentRect.width,n.cssHeight=a?a.blockSize:i.contentRect.height;let o=i.devicePixelContentBoxSize&&i.devicePixelContentBoxSize[0];n.deviceWidth=o?o.inlineSize:NaN,n.deviceHeight=o?o.blockSize:NaN,n.dpr=globalThis.devicePixelRatio||1;let l=Dn(n);e(),Ni(n,l)});try{n.resizeObserver.observe(n.canvas,{box:"device-pixel-content-box"})}catch{n.resizeObserver.observe(n.canvas,{box:"content-box"})}}let t=()=>{typeof matchMedia=="function"&&(n.dprQuery?.removeEventListener("change",n.dprListener),n.dprQuery=matchMedia(`(resolution: ${globalThis.devicePixelRatio||1}dppx)`),n.dprListener=()=>{Y.has(n.handle)&&(n.dpr=globalThis.devicePixelRatio||1,n.deviceWidth=NaN,n.deviceHeight=NaN,e(),t())},n.dprQuery.addEventListener("change",n.dprListener))};t(),typeof navigator<"u"&&navigator.windowControlsOverlay&&typeof navigator.windowControlsOverlay.addEventListener=="function"&&navigator.windowControlsOverlay.addEventListener("geometrychange",()=>{Y.has(n.handle)&&e()},{signal:n.abort.signal})}function Qo(n){n.pageVisible=document.visibilityState!=="hidden";let e=n.pageVisible&&n.intersecting;e!==n.visible&&(n.visible=e,D.OnVisibility(n.handle,e))}function Ul(n,e,t){let r=n.canvas,i=(e&gl)!==0,a=(U,G,X)=>D.OnPointer(n.handle,G,Cl(U.pointerType),U.pointerId,U.clientX-X.left,U.clientY-X.top,X.width,X.height,U.button,U.buttons,U.pressure,zt(U),U.timeStamp),o=()=>{n.rect=null};typeof globalThis.addEventListener=="function"&&(globalThis.addEventListener("resize",o,{passive:!0,signal:t}),globalThis.addEventListener("scroll",o,{capture:!0,passive:!0,signal:t}));let l=(U,G)=>r.addEventListener(U,X=>{let Re=G===Ei||G===yo||!n.rect?Dn(n):n.rect;if(G===Ei){try{r.setPointerCapture(X.pointerId)}catch{}X.preventDefault(),Fi(n)}if(G===_o&&i&&X.button===-1&&typeof X.getCoalescedEvents=="function"){let Ye=X.getCoalescedEvents();if(Ye.length>0){for(let Xe of Ye)a(Xe,G,Re);return}}a(X,G,Re)},{signal:t});l("pointerdown",Ei),l("pointerup",ol),l("pointermove",_o),l("pointerenter",yo),l("pointerleave",sl),l("pointercancel",ll);let c=!1,f=1,u=0,m=!1,g=!1,p=1,h=0,w=0,S=0,M=0,x=()=>{if(h=0,!g)return;g=!1;let U=n.rect||Dn(n);typeof D.OnGesture=="function"&&D.OnGesture(n.handle,0,3,w,S,U.width,U.height,p,0,0,0,M,performance.now()),p=1},C=(U,G)=>{G.preventDefault();let X=n.rect||Dn(n),Re=(typeof G.clientX=="number"?G.clientX:X.left)-X.left,Ye=(typeof G.clientY=="number"?G.clientY:X.top)-X.top,Xe=typeof G.scale=="number"&&Number.isFinite(G.scale)&&G.scale>0?G.scale:1,bt=typeof G.rotation=="number"&&Number.isFinite(G.rotation)?G.rotation:0,it=zt(G);U===1&&(c=!0,f=1,u=0,m=!1);let Jr=Xe-f,Vi=bt-u;if(f=Xe,u=bt,typeof D.OnGesture=="function"&&(D.OnGesture(n.handle,0,U,Re,Ye,X.width,X.height,Xe,Jr,0,0,it,G.timeStamp),m||Math.abs(Vi)>.001)){let Ts=U===3?3:m?2:1;m=!0,D.OnGesture(n.handle,1,Ts,Re,Ye,X.width,X.height,1,0,bt,Vi,it,G.timeStamp)}U===3&&(c=!1,m=!1)};r.addEventListener("gesturestart",U=>C(1,U),{passive:!1,signal:t}),r.addEventListener("gesturechange",U=>C(2,U),{passive:!1,signal:t}),r.addEventListener("gestureend",U=>C(3,U),{passive:!1,signal:t}),r.addEventListener("wheel",U=>{U.preventDefault();let G=n.rect||Dn(n),X=U.clientX-G.left,Re=U.clientY-G.top;if(U.ctrlKey&&U.deltaMode===0&&!c&&typeof D.OnGesture=="function"){let Xe=g?2:1;g||(g=!0,p=1);let bt=Math.exp(-Math.max(-100,Math.min(100,U.deltaY))*.01),it=Math.max(.001,Math.min(1e3,p*bt)),Jr=it-p;p=it,w=X,S=Re,M=zt(U),D.OnGesture(n.handle,0,Xe,X,Re,G.width,G.height,it,Jr,0,0,M,U.timeStamp),h&&clearTimeout(h),h=setTimeout(x,150);return}let Ye=typeof U.wheelDeltaY=="number"?U.wheelDeltaY:NaN;D.OnWheel(n.handle,X,Re,G.width,G.height,U.deltaX,U.deltaY,U.deltaMode,Ye,U.buttons,zt(U),U.timeStamp)},{passive:!1,signal:t}),t.addEventListener("abort",()=>{h&&(clearTimeout(h),h=0)})}var Pl=new Set(["text/plain","text/html","text/uri-list","Files"]);function Zo(n){let e=typeof n.size=="number"?n.size:-1,t=n.type||"",r=n.name||"file",i=++ko;return Ri.set(i,{kind:"r",file:n,name:r,size:e,type:t,writable:!1}),fs(i,r,e,t,!1)}function Jo(n){let e=[];if(!n)return"";for(let t=0;t<n.length;t++){let r=n[t];r&&e.push(Zo(r))}return e.join(Li)}function Eo(n){let e=++ko,t=n.name;if(n.isDirectory)return Ri.set(e,{kind:"directory",handle:n,name:t}),[e,encodeURIComponent(t),-1,"","directory"].join(Gr);let r={getFile:()=>new Promise((i,a)=>n.file(i,a))};return Ri.set(e,{kind:"r",handle:r,name:t,size:-1,writable:!1}),fs(e,t,-1,"",!1)}function Rl(n){let e=n&&n.items&&Array.from(n.items).filter(r=>r.kind==="file");if(!e||!e.length)return Jo(n&&n.files);let t=[];for(let[r,i]of e.entries()){let a,o;try{a=(i.getAsEntry||i.webkitGetAsEntry)?.call(i)}catch{}if(a?.isDirectory){t.push(Eo(a));continue}try{o=i.getAsFile?.()}catch{}o??=n.files?.[r],o?t.push(Zo(o)):a?.isFile&&t.push(Eo(a))}return t.join(Li)}function Tl(n){let e=i=>{try{return(n&&typeof n.getData=="function"?n.getData(i):"")||""}catch{return""}},t=n&&n.types?Array.from(n.types):[],r=[];for(let i of t){if(Pl.has(i))continue;let a=e(i);a&&r.push(encodeURIComponent(i)+Gr+encodeURIComponent(a))}return{text:e("text/plain"),html:e("text/html"),uris:e("text/uri-list"),custom:r.join(Li),files:Rl(n)}}function kl(n,e){let t=n.canvas,r=(a,o,l)=>{let c=o.dataTransfer,f=t.getBoundingClientRect(),u=c&&c.types?Array.from(c.types):[],m=c&&typeof c.effectAllowed=="string"?c.effectAllowed:"uninitialized",g=l?Tl(c):{text:"",html:"",uris:"",custom:"",files:""},p=D.OnDrag(n.handle,a,o.clientX-f.left,o.clientY-f.top,m,zt(o),u.join(Gr),g.text,g.html,g.uris,g.custom,g.files);return{effect:typeof p=="string"&&p.length>0?p:"none",dt:c}},i=(a,o,l)=>t.addEventListener(a,c=>{if(o===Ci){D.OnDrag(n.handle,Ci,0,0,"uninitialized",0,"","","","","","");return}let{effect:f,dt:u}=r(o,c,l);if(f!=="none"&&(c.preventDefault(),u))try{u.dropEffect=f}catch{}},{signal:e});i("dragenter",fl,!1),i("dragover",dl,!1),i("dragleave",Ci,!1),i("drop",ml,!0)}function Bl(n,e){let t=document.createElement("textarea");t.setAttribute("autocomplete","off"),t.setAttribute("autocorrect","off"),t.setAttribute("autocapitalize","off"),t.setAttribute("spellcheck","false"),t.setAttribute("aria-label",n.canvas.getAttribute("aria-label")||"AwAUI input"),t.setAttribute("inputmode","none"),t.tabIndex=-1;let r=t.style;r.position="fixed",r.left="0px",r.top="0px",r.width="1px",r.height="16px",r.padding="0",r.margin="0",r.border="0",r.outline="none",r.resize="none",r.overflow="hidden",r.whiteSpace="pre",r.opacity="0",r.color="transparent",r.background="transparent",r.caretColor="transparent",r.pointerEvents="none",r.fontSize="16px",r.zIndex="-1",document.body.appendChild(t);let i=n.handle,a=()=>{!n.composing&&t.value!==""&&(t.value="")},o=c=>f=>{let u=f.isComposing||f.keyCode===229;D.OnKey(i,c,f.code||"",f.key||"",f.keyCode|0,zt(f),!!f.repeat,u,f.timeStamp)&&f.preventDefault()};t.addEventListener("keydown",o(!0),{signal:e}),t.addEventListener("keyup",o(!1),{signal:e}),t.addEventListener("beforeinput",c=>{if(n.resetting)return;let f=c.data??(c.dataTransfer?c.dataTransfer.getData("text/plain"):null);D.OnBeforeInput(i,c.inputType||"",f,!!c.isComposing||n.composing)&&c.preventDefault()},{signal:e}),t.addEventListener("input",c=>{if(n.resetting)return;if(n.composing||c.isComposing){D.OnComposition(i,$o,t.value,t.selectionStart|0,t.selectionEnd|0);return}if((c.inputType||"").includes("Composition")){a();return}if(t.value!==""){let u=t.value;t.value="",D.OnTextInput(i,u)}},{signal:e}),t.addEventListener("compositionstart",c=>{n.resetting||(n.afterReset=!1,a(),n.composing=!0,D.OnComposition(i,cl,c.data||"",-1,-1))},{signal:e}),t.addEventListener("compositionupdate",c=>{n.resetting||(n.composing=!0,D.OnComposition(i,$o,c.data||"",t.selectionStart|0,t.selectionEnd|0))},{signal:e}),t.addEventListener("compositionend",c=>{n.resetting||n.afterReset&&!n.composing||(n.composing=!1,D.OnComposition(i,ul,c.data||"",-1,-1),setTimeout(a,0))},{signal:e}),t.addEventListener("focus",()=>{Ni(n),n.resetting||D.OnFocus(i,!0)},{signal:e}),t.addEventListener("blur",()=>{n.resetting||D.OnFocus(i,!1)},{signal:e}),t.addEventListener("paste",c=>{c.preventDefault();let f=c.clipboardData;if(!f)return;let u=f.getData("text/plain")||"",m=Jo(f.files);(u||m)&&D.OnPaste(i,u,m)},{signal:e});let l=c=>f=>{let u=D.OnCopy(i,c);u==null||!f.clipboardData||(f.clipboardData.setData("text/plain",u),f.preventDefault())};return t.addEventListener("copy",l(!1),{signal:e}),t.addEventListener("cut",l(!0),{signal:e}),t}function Fi(n){document.activeElement!==n.input&&n.input.focus({preventScroll:!0})}function es(n){let e=Y.get(n);e&&Fi(e)}function ts(n){let e=Y.get(n);if(e){e.resetting=!0;try{let t=document.activeElement===e.input;e.composing=!1,t&&e.input.blur(),e.input.value="",t&&e.input.focus({preventScroll:!0})}finally{e.resetting=!1}e.afterReset=!0,setTimeout(()=>{e.afterReset=!1},0)}}function Oi(n,e){let t=Y.get(n);t&&(t.textInput.enabled=!!e,Wi(t))}function Mi(n,e,t,r){let i=Y.get(n);i&&(i.textInput.lang=e||null,i.textInput.mode=t||"text",i.textInput.enterKeyHint=r||null,Wi(i))}function Wi(n){let e=n.input,t=n.textInput;e.setAttribute("inputmode",t.enabled?t.mode:"none"),t.lang?e.setAttribute("lang",t.lang):e.removeAttribute("lang"),t.enterKeyHint?e.setAttribute("enterkeyhint",t.enterKeyHint):e.removeAttribute("enterkeyhint")}function ns(n,e,t,r,i){let a=Y.get(n);a&&(a.caret={x:e,y:t,w:r,h:i},Ni(a))}function Ni(n,e=n.inputRect||n.canvas.getBoundingClientRect()){let t=n.cssWidth>0?e.width/n.cssWidth:1,r=n.cssHeight>0?e.height/n.cssHeight:1,i=n.caret,a=n.input.style;a.left=`${e.left+i.x*t}px`,a.top=`${e.top+i.y*r}px`,a.height=`${Math.max(1,i.h*r)}px`}function Ll(){try{if(globalThis.AWAUI_BROWSER_A11Y===0||globalThis.AWAUI_BROWSER_A11Y==="0")return!0;let n=globalThis.process&&globalThis.process.env;if(n&&n.AWAUI_BROWSER_A11Y==="0")return!0}catch{}return!1}function Dl(n){let e="";for(let t=0;t<n.length;t++){let r=n.charCodeAt(t);if(r>=55296&&r<=56319){let i=t+1<n.length?n.charCodeAt(t+1):0;if(i>=56320&&i<=57343){e+=n[t]+n[t+1],t++;continue}e+="\uFFFD"}else r>=56320&&r<=57343?e+="\uFFFD":e+=n[t]}return encodeURIComponent(e)}function Bi(n,e){return"awaui-a11y-"+n+"-"+Dl(String(e))}function P(n,e,t){if(t==null||t===""){n.getAttribute(e)!=null&&n.removeAttribute(e);return}let r=String(t);n.getAttribute(e)!==r&&n.setAttribute(e,r)}function un(n,e){(n.textContent??"")!==e&&(n.textContent=e)}function Br(n,e){let t=Number(n);return Number.isFinite(t)?Math.max(e??-1e7,Math.min(1e7,t)):0}function Co(n,e){for(let t=e;t;t=t.parentNode)if(t===n)return!0;return!1}function rs(n){let e=Y.get(n);if(!e||Ll()||typeof document>"u"||!document.body)return!1;if(e.a11y)return!0;let t=document.createElement("div");t.setAttribute("data-awaui-a11y",String(n));let r=t.style;r.position="absolute",r.opacity="0",r.pointerEvents="none",r.overflow="hidden",r.contain="layout style",r.zIndex="2147483647",r.margin="0",r.padding="0",r.border="0",document.body.appendChild(t);let i=new AbortController,a={container:t,abort:i,nodes:new Map,focusedId:null,internalFocus:!1,structure:null,resizeObserver:null};e.a11y=a;let o=()=>{try{let l=e.canvas.getBoundingClientRect(),c=Number(globalThis.scrollX??globalThis.pageXOffset??0)||0,f=Number(globalThis.scrollY??globalThis.pageYOffset??0)||0;r.left=`${l.left+c}px`,r.top=`${l.top+f}px`,r.width=`${Math.max(0,l.width)}px`,r.height=`${Math.max(0,l.height)}px`}catch{}};if(a.reposition=o,o(),typeof globalThis.addEventListener=="function"?(globalThis.addEventListener("scroll",o,{capture:!0,passive:!0,signal:i.signal}),globalThis.addEventListener("resize",o,{passive:!0,signal:i.signal})):typeof document.addEventListener=="function"&&document.addEventListener("scroll",o,{capture:!0,passive:!0,signal:i.signal}),typeof ResizeObserver=="function")try{a.resizeObserver=new ResizeObserver(o),a.resizeObserver.observe(e.canvas)}catch{a.resizeObserver=null}return!0}function is(n,e){let t=Y.get(n);if(!t||!t.a11y)return!1;let r;try{r=JSON.parse(e)}catch{return!1}if(!r||typeof r!="object"||r.v!=null&&r.v!==wo)return!1;if(t.inFrame&&t.textInput.enabled&&!t.inputRect&&(t.inputRect=t.canvas.getBoundingClientRect()),r.bounds!=null||r.edits!=null||r.moves!=null){let i=t.a11y,a=r.edits==null?r.bounds:r.moves;if(r.v!==wo||r.n!=null||!Array.isArray(a)||a.length>i.nodes.size||r.bounds!=null&&(r.moves!=null||r.edits!=null))return!1;if(r.edits!=null){if(!Array.isArray(r.edits)||r.edits.length>i.nodes.size)return!1;for(let o of r.edits){if(!Array.isArray(o)||o.length!==5||!i.nodes.has(o[0])||typeof o[4]!="boolean")return!1;for(let c=1;c<=3;c++)if(o[c]!==null&&typeof o[c]!="string")return!1;let l=i.nodes.get(o[0]).__awauiNode;if(Array.isArray(l.st)&&l.st.includes("password"))return!1}}for(let o of a)if(!Array.isArray(o)||o.length!==2||!i.nodes.has(o[0])||!Array.isArray(o[1])||o[1].length!==4||!o[1].every(Number.isFinite))return!1;!t.rect&&typeof i.reposition=="function"&&i.reposition();for(let[o,l]of a){let c=i.nodes.get(o);ls(c,l),c.__awauiNode.b=l,c.__awauiSig=null}if(r.edits!=null)for(let[o,l,c,f,u]of r.edits){let m=i.nodes.get(o),g=m.__awauiNode,p=Array.isArray(g.st)?g.st.filter(h=>h!=="selected"):[];u&&p.push("selected"),ss(t,m,{...g,nm:l,d:c,v:f,st:p},!0),m.__awauiSig=null,o===i.focusedId&&t.input&&P(t.input,"aria-label",l||t.canvas.getAttribute("aria-label")||"AwAUI input")}return!0}return Array.isArray(r.n)?(Ol(t,r),!0):!1}function as(n){let e=Y.get(n);e&&os(e)}function os(n){let e=n.a11y;if(e){if(n.a11y=null,e.abort.abort(),e.resizeObserver)try{e.resizeObserver.disconnect()}catch{}for(let t of e.nodes.values())try{t.remove()}catch{}e.nodes.clear();try{e.container.remove()}catch{}}}function Gl(n,e){let t=document.createElement("div");t.__awauiId=e,t.setAttribute("id",Bi(n.handle,e)),t.setAttribute("data-awaui-id",e);let r=t.style;r.position="absolute",r.margin="0",r.padding="0",r.border="0",r.pointerEvents="none",r.overflow="visible",r.whiteSpace="nowrap";let i=n.a11y,a=i.abort.signal;return t.addEventListener("click",o=>{o&&typeof o.preventDefault=="function"&&o.preventDefault(),xo(n,t,[Lr,Dr,Ui])},{signal:a}),t.addEventListener("keydown",o=>{let l=o&&o.key?o.key:"";if(l==="Tab"){typeof D.OnKey=="function"&&D.OnKey(n.handle,!0,o.code||"Tab","Tab",9,zt(o),!!o.repeat,!1,o.timeStamp||0)&&o&&typeof o.preventDefault=="function"&&o.preventDefault();return}let c;if(l==="Enter")c=[Lr,Dr];else if(l===" "||l==="Spacebar")c=[Dr,Lr];else if(l==="ArrowUp")c=[vl];else if(l==="ArrowDown")c=[Sl];else if(l==="ArrowRight")c=[Ui];else if(l==="ArrowLeft")c=[Pi];else return;xo(n,t,c)&&o&&typeof o.preventDefault=="function"&&o.preventDefault()},{signal:a}),t.addEventListener("focus",()=>{i.internalFocus||typeof t.__awauiId=="string"&&D.OnA11yFocus(n.handle,t.__awauiId)},{signal:a}),t.addEventListener("input",()=>{i.internalFocus||t.getAttribute("contenteditable")==="true"&&typeof t.__awauiId=="string"&&D.OnA11yAction(n.handle,t.__awauiId,Ro,t.textContent??"")},{signal:a}),t}function xo(n,e,t){let r=e.__awauiActions;if(!Array.isArray(r))return!1;for(let i of t)if(r.indexOf(i)>=0)return D.OnA11yAction(n.handle,e.__awauiId,i,null),!0;return!1}function Fl(n,e){if(n.__awauiLiveText===e)return;let t=n.__awauiLiveText===void 0;if(n.__awauiLiveText=e,t){un(n,e);return}un(n,"");let r=()=>{n.__awauiLiveText===e&&un(n,e)};typeof setTimeout=="function"?setTimeout(r,0):r()}function ss(n,e,t,r=!1){let i=Array.isArray(t.a)?t.a.filter(C=>Number.isInteger(C)&&C>=Lr&&C<=Pi):[];e.__awauiActions=i;let o=(Array.isArray(t.c)?t.c.filter(C=>typeof C=="string"&&C.length>0):[]).length===0,l=typeof t.nm=="string"?t.nm:null,c=typeof t.d=="string"?t.d:null,f=typeof t.v=="string"?t.v:null,u=new Set(Array.isArray(t.st)?t.st.filter(C=>typeof C=="string"):[]),m=typeof t.r=="string"&&t.r.length>0&&t.r.length<=64?t.r:"group",g=t.lv===Il?"polite":t.lv===vo?"assertive":null;g&&(m==="group"||m==="generic"||m==="application"||m==="paragraph")&&(m=t.lv===vo?"alert":"status"),P(e,"role",m);let p=u.has("password"),h=!p&&(m==="textbox"||m==="searchbox"||m==="spinbutton")&&i.indexOf(Ro)>=0;P(e,"contenteditable",h?"true":null),P(e,"spellcheck",h?"false":null),P(e,"aria-roledescription",p?"password":null),P(e,"aria-label",l),P(e,"aria-description",c),h?(P(e,"aria-valuetext",null),P(e,"aria-valuenow",null)):f!=null?(P(e,"aria-valuetext",f),P(e,"aria-valuenow",/^-?\d+(?:\.\d+)?$/.test(f)?f:null)):(P(e,"aria-valuetext",null),P(e,"aria-valuenow",null)),o&&!h&&!g&&un(e,l??f??""),o&&h&&un(e,f??""),o||P(e,"aria-label",l),g?(P(e,"aria-live",g),P(e,"aria-atomic","true"),o&&Fl(e,l??f??"")):(P(e,"aria-live",null),P(e,"aria-atomic",null),e.__awauiLiveText=null);let w=i.indexOf(Ui)>=0||i.indexOf(Pi)>=0,S=m==="checkbox"||m==="radio"||m==="switch"||m==="menuitemcheckbox"||m==="menuitemradio",M=!S&&i.indexOf(Dr)>=0;P(e,"aria-disabled",u.has("disabled")?"true":null),P(e,"aria-checked",S?u.has("mixed")?"mixed":u.has("checked")?"true":"false":null),P(e,"aria-selected",u.has("selected")?"true":null),P(e,"aria-expanded",u.has("expanded")?"true":w?"false":null),P(e,"aria-pressed",M?u.has("pressed")?"true":"false":null),P(e,"aria-invalid",u.has("invalid")?"true":null),P(e,"aria-busy",u.has("busy")?"true":null),P(e,"aria-required",u.has("required")?"true":null),P(e,"aria-readonly",u.has("readonly")?"true":null),P(e,"aria-multiselectable",u.has("multiselectable")?"true":null),P(e,"aria-hidden",u.has("hidden")?"true":null),P(e,"data-awaui-focused",u.has("focused")?"true":null),Number.isInteger(t.lvl)?P(e,"aria-level",String(t.lvl)):P(e,"aria-level",null),P(e,"aria-posinset",Number.isInteger(t.ps)?String(t.ps):null),P(e,"aria-setsize",Number.isInteger(t.ss)?String(t.ss):null),P(e,"aria-haspopup",typeof t.hp=="string"?t.hp:null),P(e,"aria-modal",t.md===1?"true":null),P(e,"aria-keyshortcuts",typeof t.ks=="string"?t.ks:null);let x=C=>{let U=Array.isArray(t[C])?t[C].filter(G=>typeof G=="string"&&G.length>0):[];return U.length>0?U.map(G=>Bi(n.handle,G)).join(" "):null};P(e,"aria-labelledby",x("lb")),P(e,"aria-controls",x("ct")),P(e,"aria-describedby",x("db")),P(e,"aria-activedescendant",typeof t.ad=="string"&&t.ad.length>0?Bi(n.handle,t.ad):null),e.__awauiFocusable=(h||p||i.indexOf(wl)>=0)&&!u.has("disabled")&&!u.has("hidden"),e.__awauiName=l,r||P(e,"tabindex",e.__awauiFocusable?"-1":null),ls(e,Array.isArray(t.b)?t.b:[0,0,0,0]),e.__awauiNode=t}function ls(n,e){let t=Br(e[0]),r=Br(e[1]),i=Br(e[2],0),a=Br(e[3],0);n.__awauiBx!==t&&(n.style.left=`${t}px`,n.__awauiBx=t),n.__awauiBy!==r&&(n.style.top=`${r}px`,n.__awauiBy=r),n.__awauiBw!==i&&(n.style.width=`${i}px`,n.__awauiBw=i),n.__awauiBh!==a&&(n.style.height=`${a}px`,n.__awauiBh=a)}function Ol(n,e){let t=n.a11y;if(!t)return;!n.rect&&typeof t.reposition=="function"&&t.reposition();let r=[],i=new Set;for(let p of e.n){if(!p||typeof p!="object")continue;let h=p.i;typeof h!="string"||h.length===0||h.length>4096||i.has(h)||(i.add(h),r.push(p))}for(let[p,h]of t.nodes)if(!i.has(p)){t.nodes.delete(p);try{h.remove()}catch{}}for(let p of r){let h=t.nodes.get(p.i),w=!1;h||(h=Gl(n,p.i),t.nodes.set(p.i,h),w=!0);let S=JSON.stringify(p);(w||h.__awauiSig!==S)&&(ss(n,h,p),h.__awauiSig=S)}let a=new Map;for(let p of r)if(Array.isArray(p.c))for(let h of p.c)typeof h=="string"&&i.has(h)&&!a.has(h)&&a.set(h,p.i);let o=r.map(p=>p.i+"|"+(Array.isArray(p.c)?p.c.join(","):"")).join(";"),l=o!==t.structure,c=Co(t.container,document.activeElement);if(l){for(let p of r)if(Array.isArray(p.c)&&p.c.length>0){let h=t.nodes.get(p.i);h&&un(h,"")}}for(let p of r){let h=t.nodes.get(p.i),w=a.get(p.i),S=w&&t.nodes.has(w)?t.nodes.get(w):t.container;(l||h.parentNode!==S)&&S.appendChild(h)}t.structure=o;let f=null,u=null;for(let p of r){let h=t.nodes.get(p.i);h&&(!u&&h.__awauiFocusable&&(u=h),!f&&Array.isArray(p.st)&&p.st.indexOf("focused")>=0&&(f=h))}let m=f&&f.__awauiFocusable?f:u;for(let p of r){let h=t.nodes.get(p.i);!h||!h.__awauiFocusable||P(h,"tabindex",h===m?"0":"-1")}t.focusedId=f?f.__awauiId:null;let g=f?f.getAttribute("id"):null;if(P(t.container,"aria-activedescendant",g),n.input&&(P(n.input,"aria-activedescendant",g),P(n.input,"aria-label",f&&f.__awauiName||n.canvas.getAttribute("aria-label")||"AwAUI input")),f&&f!==document.activeElement&&(c||Co(t.container,document.activeElement))){t.internalFocus=!0;try{f.focus({preventScroll:!0})}catch{try{f.focus()}catch{}}finally{t.internalFocus=!1}}}async function cs(){try{return await navigator.clipboard.readText()}catch{return null}}async function us(n){try{return await navigator.clipboard.writeText(n),!0}catch{return!1}}function fs(n,e,t,r,i){return[n,encodeURIComponent(e||""),t,encodeURIComponent(r||""),i?1:0].join(Gr)}var Uo=!1;function Ml(){return typeof window>"u"||!window.location?"/":(window.location.pathname||"/")+(window.location.search||"")+(window.location.hash||"")}function ds(){if(Uo||typeof window>"u")return;Uo=!0;let n=()=>{try{D?.OnHistoryLocationChanged(Ml())}catch{}};window.addEventListener("popstate",n,{signal:mt?.signal}),window.addEventListener("hashchange",n,{signal:mt?.signal})}var uf=globalThis.__awauiNativeViews??(globalThis.__awauiNativeViews=new Map),Po=new Map;function Wl(n){let e=n.nativeOverlay;if(e){n.nativeOverlay=null;for(let[t,r]of Po)r.w===n&&(r.abort.abort(),Po.delete(t));e.abort.abort(),e.resizeObserver?.disconnect(),e.root.remove()}}function ms(n){Y.get(n)?.nativeOverlay?.reposition()}function ps(){if(typeof navigator>"u"||typeof window>"u")return null;let n=navigator.windowControlsOverlay;if(!n||!n.visible||typeof n.getTitlebarAreaRect!="function")return null;let e=n.getTitlebarAreaRect();return e?Float64Array.of(window.innerWidth||0,e.x||0,e.y||0,e.width||0,e.height||0):null}function ff(){return typeof location<"u"&&typeof location.search=="string"?location.search:""}function df(){return typeof location<"u"&&typeof location.href=="string"?location.href:""}var pt=class{static Combine$b816d2527708b052(e,t){return Ar.Combine$a9447db7afc856cc$4b0c64ca44c753ee(e,t)}static Combine$b6ac767721be9df1(e,t,r){return Ar.Combine$3bf5ecb55ed24341$d0de5c1fa5a14957(e,t,r)}static Combine$812e06f3669ef00f(e,t,r,i){return Ar.Combine$14c32dbdd7ef437e$d4a1311fff9b40d3(e,t,r,i)}};var Nl={type:"[AwAUI.Browser]AwAUI.Browser.TextCompositionKind",width:8,unsigned:!0,flags:!1,names:["Start","Update","End"],values:[0n,1n,2n],format:ge},fn=class n{constructor(e){y(this,["[AwAUI.Browser]AwAUI.Browser.CompositionTracker","System.Object"],n.prototype,null,"AwAUI.Browser.CompositionTracker"),this._text="",this._sink=e}static MaxCommitLength=0;static MaxCompositionLength=0;$backing$IsComposing=!1;_selEnd=0;_selStart=0;_sink=null;_text=null;get_IsComposing(){return this.$backing$IsComposing}set_IsComposing(e){this.$backing$IsComposing=!!e}Handle(e,t,r,i){switch(e|0){case 0:this.Start();break;case 1:this.Update(t,r,i);break;case 2:this.End(t)}}Start(){let e=new _e;if(!this.get_IsComposing()){this.set_IsComposing(1),this._text="",this._selEnd=0,this._selStart=0;let t=this._sink;e=d(_e.$new(0,"",0,0),e),s(t).$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnComposition(b(()=>e,r=>{e=d(r,e)}))}}Update(e,t,r){let i=new _e;this.get_IsComposing()||this.Start();let a=n.Truncate(e??"",4096),o=s(a).length;if((t|0)<0&&(t=o),(r|0)<0&&(r=t),(t|0)>o&&(t=o),(r|0)>o&&(r=o),(r|0)<(t|0)){let l=r;r=t,t=l}if(!(Ze(a,this._text,4)&&(t|0)===(this._selStart|0)&&(r|0)===(this._selEnd|0))){this._text=a,this._selStart=t|0,this._selEnd=r|0;let l=this._sink;i=d(_e.$new(1,a,t,r),i),s(l).$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnComposition(b(()=>i,c=>{i=d(c,i)}))}}End(e){let t=new _e,r=n.Truncate(e??"",4096);if(this.get_IsComposing()){this.set_IsComposing(0),this._text="",this._selEnd=0,this._selStart=0;let i=this._sink;t=d(_e.$new(2,r,s(r).length,r.length),t),s(i).$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnComposition(b(()=>t,a=>{t=d(a,t)}))}s(r).length>0&&s(this._sink).$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnCommit(r)}Reset(){let e=new _e;if(this.get_IsComposing()){this.set_IsComposing(0),this._text="",this._selEnd=0,this._selStart=0;let t=this._sink;e=d(_e.$new(2,"",0,0),e),s(t).$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnComposition(b(()=>e,r=>{e=d(r,e)}))}}static Truncate(e,t){if(s(e).length<=(t|0))return e;let r=t;return(r|0)>0&&Ie.IsHighSurrogate$e8ad416f3956d699(Ce(e,r-1|0))&&(r=r-1|0),Ee(e,0,r)}},_e=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent>","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.TextCompositionEvent")}$backing$Kind=0;$backing$SelectionEnd=0;$backing$SelectionStart=0;$backing$Text=null;static $copy(e,t){return t??=new n,t.$backing$Kind=e.$backing$Kind,t.$backing$SelectionEnd=e.$backing$SelectionEnd,t.$backing$SelectionStart=e.$backing$SelectionStart,t.$backing$Text=e.$backing$Text,t}static $fromObject(e){let t=new n;return t.$backing$Kind=e.Kind|0,t.$backing$Text=e.Text,t.$backing$SelectionStart=e.SelectionStart|0,t.$backing$SelectionEnd=e.SelectionEnd|0,t}static $toObject(e){return{Kind:e.$backing$Kind>>>0,Text:e.$backing$Text,SelectionStart:e.$backing$SelectionStart,SelectionEnd:e.$backing$SelectionEnd}}static $new(e,t,r,i){let a=new n;return a.$ctor(e,t,r,i),a}$ctor(e,t,r,i){this.$backing$Kind=e,this.$backing$Text=t,this.$backing$SelectionStart=r|0,this.$backing$SelectionEnd=i|0}get_Kind(){return this.$backing$Kind}get_Text(){return this.$backing$Text}get_SelectionStart(){return this.$backing$SelectionStart}get_SelectionEnd(){return this.$backing$SelectionEnd}Equals$766471b7(e){return(this.get_Kind()|0)===(e.get_Kind()|0)&&Ze(this.get_Text(),e.get_Text(),4)&&(this.get_SelectionStart()|0)===(e.get_SelectionStart()|0)&&(this.get_SelectionEnd()|0)===(e.get_SelectionEnd()|0)?1:0}Equals(e){let t=new n,r=_(e,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent");return r!==null&&(t=J(r,"[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",!0),1)?this.Equals$766471b7(d(t)):0}GetHashCode(){return pt.Combine$812e06f3669ef00f(this.get_Kind(),ea(ne("System.StringComparer"),this.get_Text()??""),this.get_SelectionStart(),this.get_SelectionEnd())}ToString(){let e=jt(7,4);return ve(e,pr(this.get_Kind(),Nl)),Se(e,' "'),ve(e,this.get_Text()),Se(e,'" ['),ve(e,xe("System.Int32",this.get_SelectionStart(),!0)),Se(e,","),ve(e,xe("System.Int32",this.get_SelectionEnd(),!0)),Se(e,")"),Vt(e)}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}$v$System_2EPrivate_2ECoreLib_System_2EObject$Equals(e){return this.Equals(e)}$v$System_2EPrivate_2ECoreLib_System_2EObject$GetHashCode(){return this.GetHashCode()}},nt=class n{static Classify(e,t,r){if(t)return 0;if(r)switch(e){case"deleteContentBackward":return 3;case"deleteContentForward":return 4;case"insertParagraph":case"insertLineBreak":return 5}switch(e){case"insertCompositionText":case"deleteCompositionText":case"insertFromComposition":case"deleteByComposition":return 0;case"insertText":case"insertReplacementText":return 2;default:return 1}}static SanitizeCommit(e){if(!e)return"";let t=fn.Truncate(e,1048576),r=0;for(;r<s(t).length&&!n.IsDropped(Ce(t,r));)r=r+1|0;if(r===s(t).length)return t;let i=Kt(s(t).length);for(da(i,t,0,r);r<s(t).length;)n.IsDropped(Ce(t,r))||N(i,Ce(t,r)),r=r+1|0;return st(i)}static IsDropped(e){return(e|0)<32&&(e|0)!==9&&(e|0)!==10||(e|0)===127?1:0}static DeletionRange(e,t,r,i,a){if(!e.get_IsEmpty())return d(e);let o=e.get_Start();return r?(o|0)<=0?d(e):et.$new(W.Max$23282dbc94dbd584(0,o-(!(s(i).length<2)&&Ie.IsLowSurrogate$e9661726ae36fb99(i.charCodeAt(i.length-1))&&Ie.IsHighSurrogate$e8ad416f3956d699(i.charCodeAt(i.length-2))?2:1)|0),o):(o|0)>=(t|0)?d(e):et.$new(o,W.Min$691e80704494fe75(t,o+(!(s(a).length<2)&&Ie.IsHighSurrogate$e8ad416f3956d699(a.charCodeAt(0))&&Ie.IsLowSurrogate$e9661726ae36fb99(a.charCodeAt(1))?2:1)|0))}};A(new URL("./AwAUI/Browser/TextComposition.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CompositionTracker",fn.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.TextCompositionEvent",_e.prototype,_e.$copy,[],!1]],[],[],["../HashCodeCompat.js","../Platform/TextInput.js"],null);var zl={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},ee=class n{static $storageActionCollapse=0;static get ActionCollapse(){return n.$ensureInitialized(),n.$storageActionCollapse}static set ActionCollapse(e){n.$ensureInitialized(),n.$storageActionCollapse=e}static $storageActionDecrement=0;static get ActionDecrement(){return n.$ensureInitialized(),n.$storageActionDecrement}static set ActionDecrement(e){n.$ensureInitialized(),n.$storageActionDecrement=e}static $storageActionExpand=0;static get ActionExpand(){return n.$ensureInitialized(),n.$storageActionExpand}static set ActionExpand(e){n.$ensureInitialized(),n.$storageActionExpand=e}static $storageActionFocus=0;static get ActionFocus(){return n.$ensureInitialized(),n.$storageActionFocus}static set ActionFocus(e){n.$ensureInitialized(),n.$storageActionFocus=e}static $storageActionIncrement=0;static get ActionIncrement(){return n.$ensureInitialized(),n.$storageActionIncrement}static set ActionIncrement(e){n.$ensureInitialized(),n.$storageActionIncrement=e}static $storageActionInvoke=0;static get ActionInvoke(){return n.$ensureInitialized(),n.$storageActionInvoke}static set ActionInvoke(e){n.$ensureInitialized(),n.$storageActionInvoke=e}static $storageActionScrollIntoView=0;static get ActionScrollIntoView(){return n.$ensureInitialized(),n.$storageActionScrollIntoView}static set ActionScrollIntoView(e){n.$ensureInitialized(),n.$storageActionScrollIntoView=e}static $storageActionSetValue=0;static get ActionSetValue(){return n.$ensureInitialized(),n.$storageActionSetValue}static set ActionSetValue(e){n.$ensureInitialized(),n.$storageActionSetValue=e}static $storageActionToggle=0;static get ActionToggle(){return n.$ensureInitialized(),n.$storageActionToggle}static set ActionToggle(e){n.$ensureInitialized(),n.$storageActionToggle=e}static $storageFormatVersion=0;static get FormatVersion(){return n.$ensureInitialized(),n.$storageFormatVersion}static set FormatVersion(e){n.$ensureInitialized(),n.$storageFormatVersion=e}static $storageLiveAssertive=0;static get LiveAssertive(){return n.$ensureInitialized(),n.$storageLiveAssertive}static set LiveAssertive(e){n.$ensureInitialized(),n.$storageLiveAssertive=e}static $storageLiveOff=0;static get LiveOff(){return n.$ensureInitialized(),n.$storageLiveOff}static set LiveOff(e){n.$ensureInitialized(),n.$storageLiveOff=e}static $storageLivePolite=0;static get LivePolite(){return n.$ensureInitialized(),n.$storageLivePolite}static set LivePolite(e){n.$ensureInitialized(),n.$storageLivePolite=e}static $storageMaxValueLength=0;static get MaxValueLength(){return n.$ensureInitialized(),n.$storageMaxValueLength}static set MaxValueLength(e){n.$ensureInitialized(),n.$storageMaxValueLength=e}static $storages_compositeRoles=null;static get s_compositeRoles(){return n.$ensureInitialized(),n.$storages_compositeRoles}static set s_compositeRoles(e){n.$ensureInitialized(),n.$storages_compositeRoles=e}static $storages_knownStates=null;static get s_knownStates(){return n.$ensureInitialized(),n.$storages_knownStates}static set s_knownStates(e){n.$ensureInitialized(),n.$storages_knownStates=e}static Encode(e,t){if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"snapshot");let r=s(e).get_Nodes()??ie("[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot[]",Hl),i=n.ComputeActiveDescendants(r),a=Kt(256+T(r)*192|0),o=v(a,'{"v":'),l=1;v(o,lt(b(()=>l,m=>{l=m|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")));let c=v(a,',"sv":'),f=s(e).get_Version();v(c,lt(b(()=>f,m=>{f=m}),te("System.Globalization.CultureInfo|System.IFormatProvider"))),s(e).get_RootId()&&(v(a,',"r":'),n.AppendString(a,s(e).get_RootId())),v(a,',"n":[');let u=1;for(let m=0;m<(T(r)|0);m++){let g=F(r,m);(g??null)!==null&&g.get_Id()&&(u||N(a,44),u=0,n.AppendNode(a,g,i,t))}return v(a,"]}"),st(a)}static ToAriaRole(e){if(!e)return"group";let t=wr(ct(e));switch(t){case"":return"group";case"root":return"application";case"generic":return"group";case"text":case"statictext":return"paragraph";case"image":return"img";case"none":case"presentation":return"presentation";default:if(s(t).length>64)return"group";for(let r=0;r<t.length;r++){let i=t.charCodeAt(r);if(!(i>=97&&i<=122)&&!(i>=48&&i<=57)&&i!==45&&i!==95)return"group"}return t}}static IsKnownState(e){return(e??null)===null?0:ni(n.s_knownStates,e,"System.String")}static ActionCode(e){switch(e|0){case 0:return 0;case 1:return 1;case 2:return 2;case 3:return 3;case 4:return 4;case 5:return 5;case 6:return 6;case 7:return 7;case 8:return 8;default:return-1}}static TryParseAction(e,t){switch(e|0){case 0:return t.set(0),1;case 1:return t.set(1),1;case 2:return t.set(2),1;case 3:return t.set(3),1;case 4:return t.set(4),1;case 5:return t.set(5),1;case 6:return t.set(6),1;case 7:return t.set(7),1;case 8:return t.set(8),1;default:return t.set(0),0}}static CollectActions(e){let t=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),r=e?.get_Nodes()??null;if((r??null)===null)return t;for(let i=0;i<(T(r)|0);i++){let a=F(r,i);if((a??null)===null||!a.get_Id())continue;let o=s(a).get_Actions();if((o??null)!==null&&T(o)){let l=$r(T(o),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>",zl);for(let c=0;c<(T(o)|0);c++)re(l,F(o,c));tn(t,s(a).get_Id(),l,"System.String")}}return t}static SanitizeValue(e){return nt.SanitizeCommit(e)}static IsActionAllowed(e,t,r){let i;if((e??null)===null||!t||!ri(e,t,b(()=>i,a=>{i=a}),null,"System.String")||(i??null)===null)return 0;for(let a=0;a<(be(i)|0);a++)if((ot(i,a)|0)===(r|0))return 1;return 0}static AppendNode(e,t,r,i){let a=b(()=>m,x=>{m=x|0}),o,l,c,f,u,m,g=n.ToAriaRole(s(t).get_Role());v(e,'{"i":'),n.AppendString(e,t.get_Id()),v(e,',"r":'),n.AppendString(e,g),s(t).get_Name()&&(v(e,',"nm":'),n.AppendString(e,s(t).get_Name())),s(t).get_Description()&&(v(e,',"d":'),n.AppendString(e,s(t).get_Description())),s(t).get_Value()&&(v(e,',"v":'),n.AppendString(e,s(t).get_Value()));let p=s(t).get_States();if((p??null)!==null&&((typeof p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(p))|0)>0){let x=0;for(let C=0;C<((typeof p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(p))|0);C++)n.IsKnownState(typeof p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(C):F(p,C))&&(x?N(e,44):(v(e,',"st":['),x=1),n.AppendString(e,typeof p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?p.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(C):F(p,C)));x&&N(e,93)}let h=s(t).get_Actions();if((h??null)!==null&&(T(h)|0)>0){let x=0;for(let C=0;C<(T(h)|0);C++)m=n.ActionCode(F(h,C)),(m|0)>=0&&(x?N(e,44):(v(e,',"a":['),x=1),v(e,lt(a,te("System.Globalization.CultureInfo|System.IFormatProvider"))));x&&N(e,93)}v(e,',"b":'),n.AppendBounds(e,d(s(t).get_Bounds())),n.AppendIdArray(e,"c",t.get_ChildIds());let w=(t.get_LiveRegion()|0)===1?1:(t.get_LiveRegion()|0)!==2?0:2;w&&v(v(e,',"lv":'),lt(b(()=>w,x=>{w=x|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")));let S=s(t).get_HeadingLevel();(S??null)!==null&&(o=S??0,v(v(e,',"lvl":'),lt(b(()=>o,x=>{o=x|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")))),S=s(t).get_PosInSet(),(S??null)!==null&&(l=S??0,v(v(e,',"ps":'),lt(b(()=>l,x=>{l=x|0}),te("System.Globalization.CultureInfo|System.IFormatProvider")))),S=s(t).get_SetSize(),(S??null)!==null&&(c=S??0,v(v(e,',"ss":'),lt(b(()=>c,x=>{c=x|0}),te("System.Globalization.CultureInfo|System.IFormatProvider"))));let M=n.ComputeHasPopup(t,g);(M??null)!==null&&(v(e,',"hp":'),n.AppendString(e,M)),n.IsModalRole(g)&&v(e,',"md":1'),(i??null)!==null&&ri(i,s(t).get_Id(),b(()=>f,x=>{f=x}),null,"System.String")&&f&&(v(e,',"ks":'),n.AppendString(e,f)),se(r,s(t).get_Id(),b(()=>u,x=>{u=x}),null,"System.String")&&(v(e,',"ad":'),n.AppendString(e,u)),n.AppendIdArray(e,"lb",s(t).get_LabelledBy()),n.AppendIdArray(e,"ct",t.get_Controls()),n.AppendIdArray(e,"db",t.get_DescribedBy()),N(e,125)}static AppendIdArray(e,t,r){if((r??null)===null||!(typeof r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(r)))return;let i=0;for(let a=0;a<((typeof r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(r))|0);a++){let o=typeof r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(a):F(r,a);o&&(i?N(e,44):(v(v(v(e,',"'),t),'":['),i=1),n.AppendString(e,o))}i&&N(e,93)}static ComputeHasPopup(e,t){switch(t){case"combobox":return"listbox";case"button":case"menuitem":case"tab":case"treeitem":if(n.HasAction(s(e).get_Actions(),7))return"true"}return null}static IsModalRole(e){return e!=="dialog"?e==="alertdialog":1}static HasAction(e,t){if((e??null)===null)return 0;for(let r=0;r<(T(e)|0);r++)if((F(e,r)|0)===(t|0))return 1;return 0}static HasState(e,t){if((e??null)===null)return 0;for(let r=0;r<((typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e))|0);r++)if(Ze(typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(r):F(e,r),t,4))return 1;return 0}static ComputeActiveDescendants(e){let t=b(()=>r,o=>{r=o}),r,i=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");if((e??null)===null||!T(e))return i;let a=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");for(let o=0;o<(T(e)|0);o++){let l=F(e,o);(l??null)!==null&&l.get_Id()&&!wn(a,l.get_Id(),"System.String")&&Je(a,l.get_Id(),l,"System.String")}for(let o=0;o<(T(e)|0);o++){let l=F(e,o);if((l??null)===null||!l.get_Id()||!n.HasState(l.get_States(),"focused"))continue;let c=s(l).get_ParentId(),f=0;for(;c;){let u=f;if(f=u+1|0,u>=1e4||!se(a,c,t,null,"System.String"))break;if(ni(n.s_compositeRoles,n.ToAriaRole(s(r).get_Role()),"System.String")){wn(i,s(r).get_Id(),"System.String")||Je(i,s(r).get_Id(),s(l).get_Id(),"System.String");break}c=s(r).get_ParentId()}}return i}static AppendBounds(e,t){N(e,91),n.AppendNumber(e,t.get_X()),N(e,44),n.AppendNumber(e,t.get_Y()),N(e,44),n.AppendNumber(e,t.get_Width()),N(e,44),n.AppendNumber(e,t.get_Height()),N(e,93)}static AppendNumber(e,t){!Number.isNaN(t)&&!_r.IsInfinity(t)?t>=0&&t<=16777216&&Math.fround(Math.min(Math.max(t,-2147483648),2147483647)|0)===t?br(e,Math.min(Math.max(t,-2147483648),2147483647)|0):v(e,ii(t,"0.####",te("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Single")):N(e,48)}static AppendString(e,t){N(e,34),s(t);for(let r=0;r<t.length;r++){let i=t.charCodeAt(r);switch(i){case 34:v(e,'\\"');continue;case 92:v(e,"\\\\");continue;case 8:v(e,"\\b");continue;case 12:v(e,"\\f");continue;case 10:v(e,"\\n");continue;case 13:v(e,"\\r");continue;case 9:v(e,"\\t");continue}i>=32&&(i<55296||i>57343)?N(e,i):(v(e,"\\u"),v(e,ii(i,"x4",te("System.Globalization.CultureInfo|System.IFormatProvider"),"System.Int32")))}N(e,34)}};A(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",ee,[["s_compositeRoles","$storages_compositeRoles",!1],["s_knownStates","$storages_knownStates",!1]]]],["../Platform/AccessibilityBridge.js","./TextComposition.js"],()=>{ee.$ensureInitialized=()=>{ee.$ensureInitialized=()=>{};try{Fe(new URL("./AwAUI/Browser/BrowserAriaCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",()=>{let n=An(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");O(n,"disabled","System.String"),O(n,"checked","System.String"),O(n,"mixed","System.String"),O(n,"selected","System.String"),O(n,"expanded","System.String"),O(n,"pressed","System.String"),O(n,"invalid","System.String"),O(n,"busy","System.String"),O(n,"hidden","System.String"),O(n,"focused","System.String"),O(n,"required","System.String"),O(n,"readonly","System.String"),O(n,"multiselectable","System.String"),O(n,"live","System.String"),ee.s_knownStates=n;let e=An(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode");O(e,"application","System.String"),O(e,"combobox","System.String"),O(e,"grid","System.String"),O(e,"group","System.String"),O(e,"listbox","System.String"),O(e,"menu","System.String"),O(e,"menubar","System.String"),O(e,"radiogroup","System.String"),O(e,"row","System.String"),O(e,"searchbox","System.String"),O(e,"tablist","System.String"),O(e,"textbox","System.String"),O(e,"toolbar","System.String"),O(e,"tree","System.String"),O(e,"treegrid","System.String"),ee.s_compositeRoles=e})}catch(n){let e=Ne("[AwAUI.Browser]AwAUI.Browser.BrowserAriaCodec",n);throw ee.$ensureInitialized=()=>{throw e},e}}});function Hl(n){return R(null,n,"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null)}var hs={type:"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",width:32,unsigned:!1,flags:!1,names:["Invoke","Focus","Toggle","SetValue","Increment","Decrement","ScrollIntoView","Expand","Collapse","ScrollForward","ScrollBackward"],values:[0n,1n,2n,3n,4n,5n,6n,7n,8n,9n,10n],format:ge},Gn=class n{constructor(e,t,r){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserAriaCache"),this._edits=oe("System.Collections.Generic.List<System.Int32>","System.Int32"),this._moves=oe("System.Collections.Generic.List<System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>>","System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>"),this._root=e,this._nodes=t,this._parents=r}_edits=null;_moves=null;_nodes=null;_parents=null;_root=null;static Capture(e){let t=b(()=>r,f=>{r=f|0}),r,i=s(e).get_Nodes();if((i??null)===null)return null;let a=R(null,T(i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityNodeSnapshot",null),o=Ta(T(i),ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Int32>","System.Collections.Generic.KeyValuePair<System.String, System.Int32>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),l=R(j(Int32Array),T(i),"System.Int32",null);for(let f=0;f<(T(i)|0);f++){let u=F(i,f);if((u??null)===null||!u.get_Id()||wn(o,u.get_Id(),"System.String"))return null;Je(o,u.get_Id(),f,"System.String"),ut(l,f,-1,!1);let m=new Na,g=u.get_Id();m.set_Id(g);let p=u.get_ParentId();m.set_ParentId(p);let h=u.get_Role();m.set_Role(h);let w=u.get_Name();m.set_Name(w);let S=u.get_Description();m.set_Description(S);let M=u.get_Value();m.set_Value(M);let x=u.get_LiveRegion();m.set_LiveRegion(x);let C=u.get_HeadingLevel();m.set_HeadingLevel(C);let U=u.get_PosInSet();m.set_PosInSet(U);let G=u.get_SetSize();m.set_SetSize(G);let X=n.Copy$7e31ac4140c6b347(u.get_States());m.set_States(X);let Re=n.Copy(u.get_Actions());m.set_Actions(Re);let Ye=n.Copy$7e31ac4140c6b347(u.get_ChildIds());m.set_ChildIds(Ye);let Xe=n.Copy$7e31ac4140c6b347(u.get_LabelledBy());m.set_LabelledBy(Xe);let bt=n.Copy$7e31ac4140c6b347(u.get_Controls());m.set_Controls(bt);let it=n.Copy$7e31ac4140c6b347(u.get_DescribedBy());m.set_DescribedBy(it),ut(a,f,m,!1)}for(let f=0;f<a.length;f++){let u=s(I(a,f,!1)).get_ChildIds();for(let m=0;m<((typeof s(u).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?u.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(u))|0);m++){let g=typeof s(u).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?u.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(m):F(u,m);g&&se(o,g,t,0,"System.String")&&(l[r|0]??Ga())<0&&ut(l,r,f,!1)}}let c=new n(s(e).get_RootId(),a,l);for(let f=0;f<a.length;f++){let u=I(a,f,!1),m=d(c.LocalBounds(i,f));s(u).set_Bounds(m)}return c}EncodeFull(e){let t=new za;t.set_Version(e);let r=s(this)._root;t.set_RootId(r);let i=this._nodes;return t.set_Nodes(i),ee.Encode(t,null)}LocalBounds(e,t){let r=new $e,i=d(s(F(e,t)).get_Bounds()),a=I(this._parents,t,!1)|0;if((a|0)>=0){let o=F(e,a);if((o??null)!==null)return r=d(o.get_Bounds(),r),d(i.Offset(Math.fround(-n.Coordinate(r.get_X())),Math.fround(-n.Coordinate(r.get_Y()))))}return d(i)}static Coordinate(e){return!Number.isNaN(e)&&!_r.IsInfinity(e)?e:0}EncodeChanges(e,t){let r=new $e;if(Me(this._edits),Me(this._moves),(s(e).get_RootId()??null)===(this._root??null)){let i=s(e).get_Nodes();if((i??null)!==null&&(T(i)|0)===s(this._nodes).length){let a=0;for(;a<s(this._nodes).length;){let l=I(this._nodes,a,!1),c=F(i,a);if((c??null)!==null&&(s(l).get_Id()??null)===(c.get_Id()??null)&&(l.get_ParentId()??null)===(c.get_ParentId()??null)&&(l.get_Role()??null)===(c.get_Role()??null)&&(l.get_LiveRegion()|0)===(c.get_LiveRegion()|0)){let f=s(l).get_HeadingLevel(),u=c.get_HeadingLevel();if(((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&(u=s(l).get_PosInSet(),f=c.get_PosInSet(),((u??0)|0)===((f??0)|0)&((u??null)!==null|0)===((f??null)!==null|0)&&(f=s(l).get_SetSize(),u=c.get_SetSize(),((f??0)|0)===((u??0)|0)&((f??null)!==null|0)===((u??null)!==null|0)&&n.EqualBrowserActions(s(l).get_Actions(),c.get_Actions())&&n.Equal$3147571e053b086d(l.get_ChildIds(),c.get_ChildIds())&&n.Equal$3147571e053b086d(l.get_LabelledBy(),c.get_LabelledBy())&&n.Equal$3147571e053b086d(l.get_Controls(),c.get_Controls())&&n.Equal$3147571e053b086d(l.get_DescribedBy(),c.get_DescribedBy())))){if(!(!((s(l).get_Name()??null)!==(c.get_Name()??null)||(l.get_Description()??null)!==(c.get_Description()??null))&&(l.get_Value()??null)===(c.get_Value()??null)&&n.Equal$3147571e053b086d(l.get_States(),c.get_States()))){if(!t||!n.EqualExceptSelected(s(l).get_States(),c.get_States())||ee.HasState(c.get_States(),"password"))return null;re(this._edits,a)}let m=d(this.LocalBounds(i,a));if(r=d(s(l).get_Bounds(),r),!r.Equals$67e3ea7f(d(m))){if(!t)return null;re(this._moves,Zi("System.ValueTuple<System.Int32, [AwAUI.Foundation]AwAUI.Rect>",2,[a,d(m)]))}a=a+1|0;continue}}return null}if(!be(this._moves)&&!be(this._edits))return"";let o=br(v(Kt(512),'{"v":'),1);if(be(this._edits)){v(o,',"edits":[');for(let l=0;l<(be(this._edits)|0);l++){l&&N(o,44);let c=F(i,ot(this._edits,l));N(o,91),ee.AppendString(o,s(c).get_Id()),n.$local$EncodeChanges$AppendText$10_0(o,c.get_Name()),n.$local$EncodeChanges$AppendText$10_0(o,c.get_Description()),n.$local$EncodeChanges$AppendText$10_0(o,c.get_Value()),v(o,ee.HasState(c.get_States(),"selected")?",true]":",false]")}v(o,'],"moves":[')}else v(o,',"bounds":[');for(let l=0;l<(be(this._moves)|0);l++){l&&N(o,44);let c=d(ot(this._moves,l));N(o,91),ee.AppendString(o,s(I(this._nodes,$n(c,1),!1)).get_Id()),N(o,44),ee.AppendBounds(o,d($n(c,2))),N(o,93)}return st(v(o,"]}"))}}return null}CommitChanges(e){let t=d(de(this._moves));{let i=null;try{for(;pe(t);){let a=d(me(t)),o=I(this._nodes,$n(a,1),!1),l=d($n(a,2));s(o).set_Bounds(l)}}catch(a){throw i=H(a),a}finally{fe(t),i!==null&&q(i)}}let r=d(de(this._edits));{let i=null;try{for(;pe(r);){let a=me(r),o=I(this._nodes,a,!1),l=F(s(e).get_Nodes(),a),c=s(l).get_Name();s(o).set_Name(c);let f=l.get_Description();o.set_Description(f);let u=l.get_Value();o.set_Value(u);let m=n.Copy$7e31ac4140c6b347(l.get_States());o.set_States(m)}}catch(a){throw i=H(a),a}finally{fe(r),i!==null&&q(i)}}}static EqualExceptSelected(e,t){let r=0;(t??null)===null&&(t=ie("System.String[]",gs));for(let i=0;i<((typeof s(e).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e))|0);i++)if((typeof s(e).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(i):F(e,i))!=="selected"){for(;r<((typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(t))|0)&&(typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(r):F(t,r))==="selected";)r=r+1|0;if(r!==((typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(t))|0)){let a=typeof s(e).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(i):F(e,i),o=r;if(r=o+1|0,(a??null)===((typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(o):F(t,o))??null))continue}return 0}for(;r<((typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(t))|0)&&(typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(r):F(t,r))==="selected";)r=r+1|0;return r===((typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(t))|0)?1:0}static Copy(e){if((e??null)===null||!T(e))return ie("[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind[]",ql);let t=Ae(R(j(Int32Array),T(e),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,hs);for(let r=0;r<t.length;r++)ut(t,r,F(e,r)|0,!1);return t}static Copy$7e31ac4140c6b347(e){if((e??null)===null||!(typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e)))return ie("System.String[]",gs);let t=Ae(R(null,typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e),"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"]);for(let r=0;r<t.length;r++)ut(t,r,typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(r):F(e,r),!1);return t}static EqualBrowserActions(e,t){let r=b(()=>o,c=>{o=c|0}),i=b(()=>l,c=>{l=c|0}),a;if(n.Equal(e,t))return 1;let o=0,l=0;do if(a=n.$local$EqualBrowserActions$NextCode$14_0(e,r),a!==n.$local$EqualBrowserActions$NextCode$14_0(t,i))return 0;while(a>=0);return 1}static Equal(e,t){if(e===t)return 1;let r=T(e);if((r|0)!==(((t??null)===null?0:T(t))|0))return 0;for(let i=0;i<(r|0);i++)if(!Oe(ae("System.Collections.Generic.EqualityComparer<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>","[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"),F(e,i),F(t,i),"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind"))return 0;return 1}static Equal$3147571e053b086d(e,t){if(e===t)return 1;let r=typeof s(e).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e);if((r|0)!==(((t??null)===null?0:typeof t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(t))|0))return 0;for(let i=0;i<(r|0);i++)if((typeof s(e).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(i):F(e,i))!==(typeof s(t).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?t.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(i):F(t,i)))return 0;return 1}static $local$EncodeChanges$AppendText$10_0(e,t){N(e,44),t?ee.AppendString(e,t):v(e,"null")}static $local$EqualBrowserActions$NextCode$14_0(e,t){for(;(e??null)!==null&&(t.get()|0)<(T(e)|0);){let r=t.get(),i=r+1|0;t.set(i);let a=ee.ActionCode(F(e,r));if(a>=0)return a}return-1}};A(new URL("./AwAUI/Browser/BrowserAriaCache.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserAriaCache",Gn.prototype,null,[],!1]],[],[],["../Platform/AccessibilityBridge.js","../Rect.js","./BrowserAriaCodec.js"],null);function gs(n){return Ae(R(null,n,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function ql(n){return Ae(R(j(Int32Array),n,"[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind",null),null,hs)}var Fn=class n extends Cr{constructor(e){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge","System.IDisposable","[AwAUI.Platform]AwAUI.Platform.AccessibilityBridge","System.Object"],n.prototype,null,"AwAUI.Browser.Accessibility.BrowserAccessibilityBridge"),this._actions=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","System.Collections.Generic.KeyValuePair<System.String, System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.AccessibilityActionKind>>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),this._supportsPatches=!0,Cr.prototype.$ctor.call(this),this._handle=e|0}_actions=null;_cache=null;_disposed=!1;_enabled=!1;_handle=0;_supportsPatches=!1;static TryCreate(e){if(n.IsDisabledByEnvironment())return null;let t=new n(e);{let r=k(i=>{try{if((()=>{let a=_(i,"System.Exception");return a!==null&&_(a,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{t._enabled=!!rs(e)}finally{B(r)}}catch(i){if(L(r,i)===0)t._enabled=!1;else throw i}}return t._enabled?t:null}static IsDisabledByEnvironment(){{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return Ze($a("AWAUI_BROWSER_A11Y"),"0",4)}finally{B(e)}}catch(t){if(L(e,t)===0)return 0;throw t}}}Update(e){let t,r,i;if(!(!this._enabled||this._disposed||(e??null)===null)){{let a=k(o=>{try{if((()=>{let l=_(o,"System.Exception");return l!==null&&_(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let o=this._cache;if((o??null)!==null){let l=this._supportsPatches,c=o.EncodeChanges(e,l);if((c??null)!==null){if(!c.length)return;if(this.TryPublish(c)){o.CommitChanges(e);return}this._supportsPatches=!1}}r=Gn.Capture(e),t=r?.EncodeFull(e.get_Version())??ee.Encode(e,null),i=ee.CollectActions(e)}finally{B(a)}}catch(o){if(L(a,o)===0)return;throw o}}this.TryPublish(t)?(this._cache=r,this._actions=i):(this._enabled=!1,this._cache=null,ci(this._actions))}}TryPublish(e){{let t=k(r=>{try{if((()=>{let i=_(r,"System.Exception");return i!==null&&_(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{return is(this._handle,e)}finally{B(t)}}catch(r){if(L(t,r)===0)return 0;throw r}}}HandleAction(e,t,r){let i;if(s(this)._enabled&&!this._disposed&&e&&ee.TryParseAction(t,b(()=>i,a=>{i=a|0}))&&ee.IsActionAllowed(this._actions,e,i)){let a=(i|0)!==3?null:ee.SanitizeValue(r);Cr.prototype.RaiseActionRequested.call(this,new Wa(e,i,a))}}HandleFocus(e){n.prototype.HandleAction.call(this,e,1,null)}Dispose(){if(!s(this)._disposed){s(this)._disposed=!0,this._enabled=!1,ci(this._actions),this._cache=null;{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{as(s(this)._handle)}finally{B(e)}}catch(t){if(L(e,t)!==0)throw t}}}}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}};A(new URL("./AwAUI/Browser/Accessibility/BrowserAccessibilityBridge.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.Accessibility.BrowserAccessibilityBridge",Fn.prototype,null,[],!1]],[],[],["../../Platform/AccessibilityBridge.js","../BrowserAriaCache.js","../BrowserAriaCodec.js"],null);var zi=null;function Dd(n){return jl(n,1)}function $s(n){if(qi(n))return n.href;throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null)}function bs(n){let e=new Array;return e.push("System.UriFormatException"),e.push("System.FormatException"),e.push("System.SystemException"),e.push("System.Exception"),e.push("System.Object"),E(e,n,null,null)}function Gd(n,e){let t,r;if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"baseUri");if(!qi(n))throw E(["System.ArgumentOutOfRangeException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Specified argument was out of the range of valid values.",null,"baseUri");let i=Is(e??"",$s(n))??(r=bs("Invalid URI: The format of the URI could not be determined."),t=s(r),(()=>{throw t})());return Hi(i,i.href,0)}function jl(n,e){if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"uriString");let t=As(n,e);if((t??null)!==null)return t;throw s(bs((e|0)===2?"A relative URI cannot be created because the 'uriString' parameter represents an absolute URI.":/^(?:https?|wss?|ftp):/i.test(n)?"Invalid URI: The hostname could not be parsed.":"Invalid URI: The format of the URI could not be determined."))}function _s(n){return(n|0)>=48&&(n|0)<=57?n-48|0:(n|=32,(n|0)<97||(n|0)>102?-1:n-87|0)}function qi(n){let e=vs(n);return(e??null)===null||(e.Relative|0)===0?1:0}function ys(n,e){if((e|0)>s(n).length-3||(Ce(n,e)|0)!==37)return-1;let t=_s(Ce(n,e+1|0)),r=_s(Ce(n,e+2|0));return t>=0&&r>=0?t*16+r|0:-1}function Fd(n){let e=vs(n);return((e??null)===null?null:e.Original)??$s(n)}function As(n,e){if(e>>>0>2)throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Enum value was out of legal range.",null,"uriKind");let t=n.trim(),r=/^[a-z]:[\\/]/i.test(t),i=/^[a-z][a-z0-9+.-]*:/i.test(t);if(r)t="file:///"+(t??"");else if(!i&&(e|0)===1&&t.startsWith("/"))t="file://"+(t??"");else{if(!i)return(e|0)!==1?Hi({},n,1):null;if(/^(?:https?|wss?|ftp):/i.test(t)&&(t.indexOf("://")|0)!==(t.indexOf(":")|0))return null}if((e|0)===2)return null;let a=Is(t,null);return(a??null)===null?null:Hi(a,n,0)}function Hi(n,e,t){Ki(n,"System.Uri|System.ISpanFormattable|System.IFormattable|System.IEquatable<System.Uri>|System.Runtime.Serialization.ISerializable|System.Object");let r=zi??=new WeakMap,i={Original:null,Relative:!1};return i.Original=e,i.Relative=t,r.set(n,i),n}function ws(n){if(!qi(n))throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"This operation is not supported for a relative URI.",null,null);let e=n.protocol,t=e.length-1|0;return e.slice(0,0+(t|0))}function vs(n){if((n??null)===null)throw E(["System.NullReferenceException","System.SystemException","System.Exception","System.Object"],"Object reference not set to an instance of an object.",null,null);return(zi??null)===null?null:zi.get(n)}function Ss(n,e,t){let r=t,i=(n??null)===null?null:As(n,e);return r.set(i),(t.get()??null)!==null?1:0}function Is(n,e){{let t=k(r=>0);try{try{return new URL(n,e??void 0)}finally{B(t)}}catch(r){if(L(t,r)===0)return null;throw r}}}function dn(n){if((n??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"stringToUnescape");if(!n.includes("%"))return n;{let e=k(t=>0);try{try{return globalThis.decodeURIComponent(n)}finally{B(e)}}catch(t){if(L(e,t)===0)return Vl(n);throw t}}}function Vl(n){let e,t,r,i="",a=0,o=0;for(;(o+2|0)<s(n).length;){e:{t:{r:{n:{if((Ce(n,o)|0)!==37)break e;if(e=ys(n,o),t=e<0?1:0,!t){if(e<194){if(e>=128)break n}else if(e>244)break n;r=0;break r}break t}r=1}t=r}if(t)break e;let c=e<128?1:e<224?2:e>=240?4:3,f=c!==1?e&127>>c:e;for(let u=1;u<c;u++){let m=ys(n,o+3*u|0);if(m<128||m>191){f=-1;break}f=f<<6|m&63}if(f>=0&&f<=1114111&&!(f>=55296&&f<=57343)&&!(c===3&&f<2048)&&!(c===4&&f<65536)){let u=o-a|0;i=(i??"")+(n.slice(a|0,(a|0)+(u|0))??"")+(Ie.ConvertFromUtf32(f)??""),a=o+3*c|0,o=a-1|0}break e}o=o+1|0}let l=s(n).length-a|0;return(i??"")+(n.slice(a|0,(a|0)+(l|0))??"")}var ue=class n{static $storageMap=null;static get Map(){return n.$ensureInitialized(),n.$storageMap}static set Map(e){n.$ensureInitialized(),n.$storageMap=e}static $storageMaxCodeLength=0;static get MaxCodeLength(){return n.$ensureInitialized(),n.$storageMaxCodeLength}static set MaxCodeLength(e){n.$ensureInitialized(),n.$storageMaxCodeLength=e}static Build(){let e=b(()=>t,r=>{t=d(r,t)}),t=new On;return t.m=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","System.Collections.Generic.KeyValuePair<System.String, [AwAUI.Platform]AwAUI.Platform.PhysicalKey>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),n.$local$Build$Add$2_0(1,"KeyA",e),n.$local$Build$Add$2_0(2,"KeyB",e),n.$local$Build$Add$2_0(3,"KeyC",e),n.$local$Build$Add$2_0(4,"KeyD",e),n.$local$Build$Add$2_0(5,"KeyE",e),n.$local$Build$Add$2_0(6,"KeyF",e),n.$local$Build$Add$2_0(7,"KeyG",e),n.$local$Build$Add$2_0(8,"KeyH",e),n.$local$Build$Add$2_0(9,"KeyI",e),n.$local$Build$Add$2_0(10,"KeyJ",e),n.$local$Build$Add$2_0(11,"KeyK",e),n.$local$Build$Add$2_0(12,"KeyL",e),n.$local$Build$Add$2_0(13,"KeyM",e),n.$local$Build$Add$2_0(14,"KeyN",e),n.$local$Build$Add$2_0(15,"KeyO",e),n.$local$Build$Add$2_0(16,"KeyP",e),n.$local$Build$Add$2_0(17,"KeyQ",e),n.$local$Build$Add$2_0(18,"KeyR",e),n.$local$Build$Add$2_0(19,"KeyS",e),n.$local$Build$Add$2_0(20,"KeyT",e),n.$local$Build$Add$2_0(21,"KeyU",e),n.$local$Build$Add$2_0(22,"KeyV",e),n.$local$Build$Add$2_0(23,"KeyW",e),n.$local$Build$Add$2_0(24,"KeyX",e),n.$local$Build$Add$2_0(25,"KeyY",e),n.$local$Build$Add$2_0(26,"KeyZ",e),n.$local$Build$Add$2_0(27,"Digit0",e),n.$local$Build$Add$2_0(28,"Digit1",e),n.$local$Build$Add$2_0(29,"Digit2",e),n.$local$Build$Add$2_0(30,"Digit3",e),n.$local$Build$Add$2_0(31,"Digit4",e),n.$local$Build$Add$2_0(32,"Digit5",e),n.$local$Build$Add$2_0(33,"Digit6",e),n.$local$Build$Add$2_0(34,"Digit7",e),n.$local$Build$Add$2_0(35,"Digit8",e),n.$local$Build$Add$2_0(36,"Digit9",e),n.$local$Build$Add$2_0(37,"Enter",e),n.$local$Build$Add$2_0(38,"Escape",e),n.$local$Build$Add$2_0(39,"Backspace",e),n.$local$Build$Add$2_0(40,"Tab",e),n.$local$Build$Add$2_0(41,"Space",e),n.$local$Build$Add$2_0(42,"Minus",e),n.$local$Build$Add$2_0(43,"Equal",e),n.$local$Build$Add$2_0(44,"BracketLeft",e),n.$local$Build$Add$2_0(45,"BracketRight",e),n.$local$Build$Add$2_0(46,"Backslash",e),n.$local$Build$Add$2_0(47,"Semicolon",e),n.$local$Build$Add$2_0(48,"Quote",e),n.$local$Build$Add$2_0(49,"Backquote",e),n.$local$Build$Add$2_0(50,"Comma",e),n.$local$Build$Add$2_0(51,"Period",e),n.$local$Build$Add$2_0(52,"Slash",e),n.$local$Build$Add$2_0(53,"CapsLock",e),n.$local$Build$Add$2_0(54,"F1",e),n.$local$Build$Add$2_0(55,"F2",e),n.$local$Build$Add$2_0(56,"F3",e),n.$local$Build$Add$2_0(57,"F4",e),n.$local$Build$Add$2_0(58,"F5",e),n.$local$Build$Add$2_0(59,"F6",e),n.$local$Build$Add$2_0(60,"F7",e),n.$local$Build$Add$2_0(61,"F8",e),n.$local$Build$Add$2_0(62,"F9",e),n.$local$Build$Add$2_0(63,"F10",e),n.$local$Build$Add$2_0(64,"F11",e),n.$local$Build$Add$2_0(65,"F12",e),n.$local$Build$Add$2_0(66,"Insert",e),n.$local$Build$Add$2_0(67,"Delete",e),n.$local$Build$Add$2_0(68,"Home",e),n.$local$Build$Add$2_0(69,"End",e),n.$local$Build$Add$2_0(70,"PageUp",e),n.$local$Build$Add$2_0(71,"PageDown",e),n.$local$Build$Add$2_0(72,"ArrowLeft",e),n.$local$Build$Add$2_0(73,"ArrowRight",e),n.$local$Build$Add$2_0(74,"ArrowUp",e),n.$local$Build$Add$2_0(75,"ArrowDown",e),n.$local$Build$Add$2_0(76,"ShiftLeft",e),n.$local$Build$Add$2_0(77,"ShiftRight",e),n.$local$Build$Add$2_0(78,"ControlLeft",e),n.$local$Build$Add$2_0(79,"ControlRight",e),n.$local$Build$Add$2_0(80,"AltLeft",e),n.$local$Build$Add$2_0(81,"AltRight",e),n.$local$Build$Add$2_0(82,"MetaLeft",e),n.$local$Build$Add$2_0(83,"MetaRight",e),n.$local$Build$Add$2_0(84,"ContextMenu",e),n.$local$Build$Add$2_0(85,"NumLock",e),n.$local$Build$Add$2_0(86,"Numpad0",e),n.$local$Build$Add$2_0(87,"Numpad1",e),n.$local$Build$Add$2_0(88,"Numpad2",e),n.$local$Build$Add$2_0(89,"Numpad3",e),n.$local$Build$Add$2_0(90,"Numpad4",e),n.$local$Build$Add$2_0(91,"Numpad5",e),n.$local$Build$Add$2_0(92,"Numpad6",e),n.$local$Build$Add$2_0(93,"Numpad7",e),n.$local$Build$Add$2_0(94,"Numpad8",e),n.$local$Build$Add$2_0(95,"Numpad9",e),n.$local$Build$Add$2_0(96,"NumpadAdd",e),n.$local$Build$Add$2_0(97,"NumpadSubtract",e),n.$local$Build$Add$2_0(98,"NumpadMultiply",e),n.$local$Build$Add$2_0(99,"NumpadDivide",e),n.$local$Build$Add$2_0(100,"NumpadDecimal",e),n.$local$Build$Add$2_0(101,"NumpadEnter",e),n.$local$Build$Add$2_0(102,"NumpadEqual",e),n.$local$Build$Add$2_0(103,"NumpadComma",e),n.$local$Build$Add$2_0(104,"IntlBackslash",e),n.$local$Build$Add$2_0(105,"IntlRo",e),n.$local$Build$Add$2_0(106,"IntlYen",e),n.$local$Build$Add$2_0(107,"PrintScreen",e),n.$local$Build$Add$2_0(108,"ScrollLock",e),n.$local$Build$Add$2_0(109,"Pause",e),n.$local$Build$Add$2_0(110,"F13",e),n.$local$Build$Add$2_0(111,"F14",e),n.$local$Build$Add$2_0(112,"F15",e),n.$local$Build$Add$2_0(113,"F16",e),n.$local$Build$Add$2_0(114,"F17",e),n.$local$Build$Add$2_0(115,"F18",e),n.$local$Build$Add$2_0(116,"F19",e),n.$local$Build$Add$2_0(117,"F20",e),n.$local$Build$Add$2_0(118,"F21",e),n.$local$Build$Add$2_0(119,"F22",e),n.$local$Build$Add$2_0(120,"F23",e),n.$local$Build$Add$2_0(121,"F24",e),n.$local$Build$Add$2_0(82,"OSLeft",e),n.$local$Build$Add$2_0(83,"OSRight",e),t.m}static ToPhysicalKey(e){let t;return!e||e.length>32?0:se(n.Map,e,b(()=>t,r=>{t=r|0}),0,"System.String")?t:0}static ToModifiers(e){let t=0;return e&1&&(t=1),e&2&&(t|=2),e&4&&(t|=4),e&8&&(t|=8),t}static ToKeyModifiers(e,t){let r=n.ToModifiers(e);return mn.IsAltGraphText(r,t,(e&16)!==0?1:0)?((r&6)===6?r&249:r&251)|16:r}static ToLogicalKey(e){if(!e||e.length>32)return null;for(let t=0;t<e.length;t++){let r=e.charCodeAt(t);if(r<32||r===127)return null}return e}static $local$Build$Add$2_0(e,t,r){Je(r.get().m,t,e,"System.String")}},On=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0")}m=null;static $copy(e,t){return t??=new n,t.m=e.m,t}},mn=class n{static ImeProcessKeyCode=0;static ShouldForward(e,t){return!e&&(t|0)!==229?1:0}static ShouldPreventDefault(e,t,r,i,a,o){if(!n.ShouldForward(r,i)||n.IsAltGraphText(t,a,o))return 0;let l=(t&10)!==0?1:0;switch(e|0){case 58:case 65:case 3:case 18:case 22:case 24:return 0;case 9:case 10:return((!l||!(t&5))&&l)|0;case 37:case 38:case 39:case 40:case 66:case 67:case 68:case 69:case 70:case 71:case 72:case 73:case 74:case 75:case 101:return 1;default:return l}}static IsAltGraphText(e,t,r){return e&8||!r&&((e&6)!==6||(t??null)!==null&&t.length===1&&n.IsAsciiLetterOrDigit(t.charCodeAt(0)))?0:t!=="Dead"?n.IsPrintableKeyValue(t):1}static IsAsciiLetterOrDigit(e){return(e|0)>=97&&(e|0)<=122||(e|0)>=65&&(e|0)<=90||(e|0)>=48&&(e|0)<=57?1:0}static IsPrintableKeyValue(e){return(e??null)===null?0:e.length===1?!Ie.IsControl$ff14a3e628df54c3(e.charCodeAt(0))&&(Ie.IsSurrogate$dcbad4b50695fe35(e.charCodeAt(0))|0)===0?1:0:e.length===2?Ie.IsSurrogatePair$f86ded291f27bbd9(e.charCodeAt(0),e.charCodeAt(1)):0}};A(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap/<>c__DisplayClass2_0",On.prototype,On.$copy,[],!1]],[],[["[AwAUI.Browser]AwAUI.Browser.DomKeyMap",ue,[["Map","$storageMap",!1]]]],[],()=>{ue.$ensureInitialized=()=>{ue.$ensureInitialized=()=>{};try{Fe(new URL("./AwAUI/Browser/DomKeyMap.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.DomKeyMap",()=>{ue.Map=ue.Build()})}catch(n){let e=Ne("[AwAUI.Browser]AwAUI.Browser.DomKeyMap",n);throw ue.$ensureInitialized=()=>{throw e},e}}});var z=class n{static CompositionEnd=0;static CompositionStart=0;static CompositionUpdate=0;static DeltaLine=0;static DeltaPage=0;static DeltaPixel=0;static DeviceMouse=0;static DevicePen=0;static DeviceTouch=0;static MaxCoordinate=0;static ModAlt=0;static ModAltGraph=0;static ModControl=0;static ModMeta=0;static ModShift=0;static PointerCancel=0;static PointerDown=0;static PointerEnter=0;static PointerLeave=0;static PointerMove=0;static PointerUp=0;static WheelLineStep=0;static IsFinite(e){return!Number.isNaN(e)&&Math.abs(e)!==1/0?1:0}static Sanitize(e,t,r,i){return n.IsFinite(e)?e<t?t:e>r?r:e:i}static ToTimeSpan(e){return!n.IsFinite(e)||e<=0?d(Qe.Zero):(e>9e12&&(e=9e12),d(Qe.FromTicks(wa(e*1e4))))}};var Or=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.DomGestureSample","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.DomGestureSample")}$backing$DeltaRotation=0;$backing$DeltaScale=0;$backing$Kind=0;$backing$Modifiers=0;$backing$OffsetX=0;$backing$OffsetY=0;$backing$Phase=0;$backing$RectHeight=0;$backing$RectWidth=0;$backing$Rotation=0;$backing$Scale=0;$backing$TimeMs=0;static $copy(e,t){return t??=new n,t.$backing$DeltaRotation=e.$backing$DeltaRotation,t.$backing$DeltaScale=e.$backing$DeltaScale,t.$backing$Kind=e.$backing$Kind,t.$backing$Modifiers=e.$backing$Modifiers,t.$backing$OffsetX=e.$backing$OffsetX,t.$backing$OffsetY=e.$backing$OffsetY,t.$backing$Phase=e.$backing$Phase,t.$backing$RectHeight=e.$backing$RectHeight,t.$backing$RectWidth=e.$backing$RectWidth,t.$backing$Rotation=e.$backing$Rotation,t.$backing$Scale=e.$backing$Scale,t.$backing$TimeMs=e.$backing$TimeMs,t}$fieldsEqual(e){return!(!$(this.$backing$Kind,e.$backing$Kind,"System.Int32")||!$(this.$backing$Phase,e.$backing$Phase,"System.Int32")||!$(this.$backing$OffsetX,e.$backing$OffsetX,"System.Double")||!$(this.$backing$OffsetY,e.$backing$OffsetY,"System.Double")||!$(this.$backing$RectWidth,e.$backing$RectWidth,"System.Double")||!$(this.$backing$RectHeight,e.$backing$RectHeight,"System.Double")||!$(this.$backing$Scale,e.$backing$Scale,"System.Double")||!$(this.$backing$DeltaScale,e.$backing$DeltaScale,"System.Double")||!$(this.$backing$Rotation,e.$backing$Rotation,"System.Double")||!$(this.$backing$DeltaRotation,e.$backing$DeltaRotation,"System.Double")||!$(this.$backing$Modifiers,e.$backing$Modifiers,"System.Int32")||!$(this.$backing$TimeMs,e.$backing$TimeMs,"System.Double"))}$hashCode(){return Z(this.$backing$Kind,"System.Int32")}static $new(e,t,r,i,a,o,l,c,f,u,m,g){let p=new n;return p.$ctor(e,t,r,i,a,o,l,c,f,u,m,g),p}$ctor(e,t,r,i,a,o,l,c,f,u,m,g){this.$backing$Kind=e|0,this.$backing$Phase=t|0,this.$backing$OffsetX=r,this.$backing$OffsetY=i,this.$backing$RectWidth=a,this.$backing$RectHeight=o,this.$backing$Scale=l,this.$backing$DeltaScale=c,this.$backing$Rotation=f,this.$backing$DeltaRotation=u,this.$backing$Modifiers=m|0,this.$backing$TimeMs=g}get_Kind(){return this.$backing$Kind}get_Phase(){return this.$backing$Phase}get_OffsetX(){return this.$backing$OffsetX}get_OffsetY(){return this.$backing$OffsetY}get_RectWidth(){return this.$backing$RectWidth}get_RectHeight(){return this.$backing$RectHeight}get_Scale(){return this.$backing$Scale}get_DeltaScale(){return this.$backing$DeltaScale}get_Rotation(){return this.$backing$Rotation}get_DeltaRotation(){return this.$backing$DeltaRotation}get_Modifiers(){return this.$backing$Modifiers}get_TimeMs(){return this.$backing$TimeMs}},Mr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.DomPointerSample","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.DomPointerSample")}$backing$Button=0;$backing$Buttons=0;$backing$Device=0;$backing$Kind=0;$backing$Modifiers=0;$backing$OffsetX=0;$backing$OffsetY=0;$backing$PointerId=0;$backing$Pressure=0;$backing$RectHeight=0;$backing$RectWidth=0;$backing$TimeMs=0;static $copy(e,t){return t??=new n,t.$backing$Button=e.$backing$Button,t.$backing$Buttons=e.$backing$Buttons,t.$backing$Device=e.$backing$Device,t.$backing$Kind=e.$backing$Kind,t.$backing$Modifiers=e.$backing$Modifiers,t.$backing$OffsetX=e.$backing$OffsetX,t.$backing$OffsetY=e.$backing$OffsetY,t.$backing$PointerId=e.$backing$PointerId,t.$backing$Pressure=e.$backing$Pressure,t.$backing$RectHeight=e.$backing$RectHeight,t.$backing$RectWidth=e.$backing$RectWidth,t.$backing$TimeMs=e.$backing$TimeMs,t}$fieldsEqual(e){return!(!$(this.$backing$Kind,e.$backing$Kind,"System.Int32")||!$(this.$backing$Device,e.$backing$Device,"System.Int32")||!$(this.$backing$PointerId,e.$backing$PointerId,"System.Int32")||!$(this.$backing$OffsetX,e.$backing$OffsetX,"System.Double")||!$(this.$backing$OffsetY,e.$backing$OffsetY,"System.Double")||!$(this.$backing$RectWidth,e.$backing$RectWidth,"System.Double")||!$(this.$backing$RectHeight,e.$backing$RectHeight,"System.Double")||!$(this.$backing$Button,e.$backing$Button,"System.Int32")||!$(this.$backing$Buttons,e.$backing$Buttons,"System.Int32")||!$(this.$backing$Pressure,e.$backing$Pressure,"System.Double")||!$(this.$backing$Modifiers,e.$backing$Modifiers,"System.Int32")||!$(this.$backing$TimeMs,e.$backing$TimeMs,"System.Double"))}$hashCode(){return Z(this.$backing$Kind,"System.Int32")}static $new(e,t,r,i,a,o,l,c,f,u,m,g){let p=new n;return p.$ctor(e,t,r,i,a,o,l,c,f,u,m,g),p}$ctor(e,t,r,i,a,o,l,c,f,u,m,g){this.$backing$Kind=e|0,this.$backing$Device=t|0,this.$backing$PointerId=r|0,this.$backing$OffsetX=i,this.$backing$OffsetY=a,this.$backing$RectWidth=o,this.$backing$RectHeight=l,this.$backing$Button=c|0,this.$backing$Buttons=f|0,this.$backing$Pressure=u,this.$backing$Modifiers=m|0,this.$backing$TimeMs=g}get_Kind(){return this.$backing$Kind}get_Device(){return this.$backing$Device}get_PointerId(){return this.$backing$PointerId}get_OffsetX(){return this.$backing$OffsetX}get_OffsetY(){return this.$backing$OffsetY}get_RectWidth(){return this.$backing$RectWidth}get_RectHeight(){return this.$backing$RectHeight}get_Button(){return this.$backing$Button}get_Buttons(){return this.$backing$Buttons}get_Pressure(){return this.$backing$Pressure}get_Modifiers(){return this.$backing$Modifiers}get_TimeMs(){return this.$backing$TimeMs}},Wr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.DomWheelSample","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.DomWheelSample")}$backing$Buttons=0;$backing$DeltaMode=0;$backing$DeltaX=0;$backing$DeltaY=0;$backing$LegacyWheelDeltaY=0;$backing$Modifiers=0;$backing$OffsetX=0;$backing$OffsetY=0;$backing$RectHeight=0;$backing$RectWidth=0;$backing$TimeMs=0;static $copy(e,t){return t??=new n,t.$backing$Buttons=e.$backing$Buttons,t.$backing$DeltaMode=e.$backing$DeltaMode,t.$backing$DeltaX=e.$backing$DeltaX,t.$backing$DeltaY=e.$backing$DeltaY,t.$backing$LegacyWheelDeltaY=e.$backing$LegacyWheelDeltaY,t.$backing$Modifiers=e.$backing$Modifiers,t.$backing$OffsetX=e.$backing$OffsetX,t.$backing$OffsetY=e.$backing$OffsetY,t.$backing$RectHeight=e.$backing$RectHeight,t.$backing$RectWidth=e.$backing$RectWidth,t.$backing$TimeMs=e.$backing$TimeMs,t}$fieldsEqual(e){return!(!$(this.$backing$OffsetX,e.$backing$OffsetX,"System.Double")||!$(this.$backing$OffsetY,e.$backing$OffsetY,"System.Double")||!$(this.$backing$RectWidth,e.$backing$RectWidth,"System.Double")||!$(this.$backing$RectHeight,e.$backing$RectHeight,"System.Double")||!$(this.$backing$DeltaX,e.$backing$DeltaX,"System.Double")||!$(this.$backing$DeltaY,e.$backing$DeltaY,"System.Double")||!$(this.$backing$DeltaMode,e.$backing$DeltaMode,"System.Int32")||!$(this.$backing$LegacyWheelDeltaY,e.$backing$LegacyWheelDeltaY,"System.Double")||!$(this.$backing$Buttons,e.$backing$Buttons,"System.Int32")||!$(this.$backing$Modifiers,e.$backing$Modifiers,"System.Int32")||!$(this.$backing$TimeMs,e.$backing$TimeMs,"System.Double"))}$hashCode(){return Z(this.$backing$OffsetX,"System.Double")}static $new(e,t,r,i,a,o,l,c,f,u,m){let g=new n;return g.$ctor(e,t,r,i,a,o,l,c,f,u,m),g}$ctor(e,t,r,i,a,o,l,c,f,u,m){this.$backing$OffsetX=e,this.$backing$OffsetY=t,this.$backing$RectWidth=r,this.$backing$RectHeight=i,this.$backing$DeltaX=a,this.$backing$DeltaY=o,this.$backing$DeltaMode=l|0,this.$backing$LegacyWheelDeltaY=c,this.$backing$Buttons=f|0,this.$backing$Modifiers=u|0,this.$backing$TimeMs=m}get_OffsetX(){return this.$backing$OffsetX}get_OffsetY(){return this.$backing$OffsetY}get_RectWidth(){return this.$backing$RectWidth}get_RectHeight(){return this.$backing$RectHeight}get_DeltaX(){return this.$backing$DeltaX}get_DeltaY(){return this.$backing$DeltaY}get_DeltaMode(){return this.$backing$DeltaMode}get_LegacyWheelDeltaY(){return this.$backing$LegacyWheelDeltaY}get_Buttons(){return this.$backing$Buttons}get_Modifiers(){return this.$backing$Modifiers}get_TimeMs(){return this.$backing$TimeMs}},pn=class n{static TryTranslate(e,t,r){let i,a=n.ToButtons(e.get().get_Buttons()),o=n.ToButton(e.get().get_Button());switch(e.get().get_Kind()|0){case 0:i=0;break;case 1:i=1;break;case 3:i=3,o=0;break;case 4:i=4,o=0;break;case 5:i=5,o=0;break;case 2:o?i=a&o?0:1:i=2;break;default:return r.set(new Ft),0}switch(i){case 1:a&=~o&255;break;case 0:a|=o}let l=n.ToDevice(e.get().get_Device()),c=d(n.ToLogical(e.get().get_OffsetX(),e.get().get_OffsetY(),e.get().get_RectWidth(),e.get().get_RectHeight(),d(t))),f=globalThis.Math.fround(z.Sanitize(e.get().get_Pressure(),0,1,a?.5:0));return r.set(Ft.$new$6aad60bfaebe5ac4(i,l,BigInt(e.get().get_PointerId()),d(c),o,a,ue.ToModifiers(e.get().get_Modifiers()),d(z.ToTimeSpan(e.get().get_TimeMs())),f,0,0,0)),1}static TranslateWheel$76f36d8556761d33(e,t,r){let i,a,o=z.Sanitize(e.get().get_DeltaX(),-1e7,1e7,0),l=z.Sanitize(e.get().get_DeltaY(),-1e7,1e7,0);switch(e.get().get_DeltaMode()|0){case 1:o*=40,l*=40;break;case 2:o*=t.get_Width()>0?t.get_Width():800,l*=t.get_Height()>0?t.get_Height():600;break}let c=globalThis.Math.fround(z.Sanitize(-o,-1e7,1e7,0)),f=globalThis.Math.fround(z.Sanitize(-l,-1e7,1e7,0)),u=d(n.ToLogical(e.get().get_OffsetX(),e.get().get_OffsetY(),e.get().get_RectWidth(),e.get().get_RectHeight(),d(t)));switch(e.get().get_DeltaMode()|0){case 1:i=1;break;case 2:i=2;break;default:i=0}if(n.IsPreciseWheel(e.get().get_DeltaMode(),e.get().get_LegacyWheelDeltaY()))a=1;else if(i)a=0;else{let p=e.get().get_TimeMs()-r.get();a=p>=0&&p<=80?1:0}let m=r,g=a?e.get().get_TimeMs():-1/0;return m.set(g),d(Ft.CreateWheel(d(u),c,f,i,a,0,0,n.ToButtons(e.get().get_Buttons()),ue.ToModifiers(e.get().get_Modifiers()),d(z.ToTimeSpan(e.get().get_TimeMs())),0,0n))}static IsPreciseWheel(e,t){if(e)return 0;if(!z.IsFinite(t)||t===0)return 1;{let r=W.IEEERemainder(t,120);return globalThis.Math.abs(r)>1e-6?1:0}}static ToLogical(e,t,r,i,a){let o=z.Sanitize(e,-1e7,1e7,0),l=z.Sanitize(t,-1e7,1e7,0);z.IsFinite(r)&&r>.001&&a.get_Width()>0&&(o*=a.get_Width()/r),z.IsFinite(i)&&i>.001&&a.get_Height()>0&&(l*=a.get_Height()/i);let c=z.Sanitize(o,-1e7,1e7,0),f=z.Sanitize(l,-1e7,1e7,0);return yr.$new(globalThis.Math.fround(c),globalThis.Math.fround(f))}static ToDevice(e){switch(e|0){case 1:return 1;case 2:return 2;default:return 0}}static ToButton(e){switch(e|0){case 0:return 1;case 1:return 4;case 2:return 2;case 3:return 8;case 4:return 16;default:return 0}}static ToButtons(e){let t=0;return e&1&&(t=1),e&2&&(t|=2),e&4&&(t|=4),e&8&&(t|=8),e&16&&(t|=16),t}static TranslateGesture(e,t){let r,i=d(n.ToLogical(e.get().get_OffsetX(),e.get().get_OffsetY(),e.get().get_RectWidth(),e.get().get_RectHeight(),d(t))),a=ue.ToModifiers(e.get().get_Modifiers()),o=d(z.ToTimeSpan(e.get().get_TimeMs()));switch(e.get().get_Phase()|0){case 1:r=1;break;case 2:r=2;break;case 3:r=3;break;case 4:r=4;break;default:r=0}switch(e.get().get_Kind()|0){case 1:return d(Gt.CreateRotate(r,d(i),globalThis.Math.fround(e.get().get_Rotation()),globalThis.Math.fround(e.get().get_DeltaRotation()),a,d(o),2));case 2:return d(Gt.CreateSwipe(r,d(i),globalThis.Math.fround(e.get().get_DeltaScale()),globalThis.Math.fround(e.get().get_DeltaRotation()),a,d(o),0));case 3:return d(Gt.CreateSmartMagnify(d(i),a,d(o)));default:return d(Gt.CreatePinch(r,d(i),globalThis.Math.fround(e.get().get_Scale()),globalThis.Math.fround(e.get().get_DeltaScale()),a,d(o),2))}}};A(new URL("./AwAUI/Browser/PointerTranslator.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DomGestureSample",Or.prototype,Or.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomPointerSample",Mr.prototype,Mr.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.DomWheelSample",Wr.prototype,Wr.$copy,[],!1]],[],[],["../Platform/GestureInput.js","../Platform/Input.js","../Point.js","./DomKeyMap.js","./DomProtocol.js"],null);var ye=class{$backing$Events=null;$backing$NonClientHitTest=null;get_Events(){return s(this).$backing$Events}set_Events(e){this.$backing$Events=e}SetClientSize(e){}get_ExcludeFromCapture(){return 0}get_Backdrop(){return 0}get_UsesClientSideDecorations(){return 0}get_NonClientHitTest(){return this.$backing$NonClientHitTest}set_NonClientHitTest(e){this.$backing$NonClientHitTest=e}get_PreferredScrollbarStyle(){return 0}get_SupportsTrackpadBounce(){return 0}get_PreferredScrollEdgeEffect(){return this.get_SupportsTrackpadBounce()?1:0}get_HasTrackpadScrollContact(){return 0}get_InterpolatePreciseWheel(){return 0}SetModalBlocked(e){}Dispose(){this.Close()}$ctor(){}};function ji(n,e,t,r){ka(n),tn(Ba(n),e,t,r)}var Be=class n{static AllEffects=0;static DropKind=0;static EnterKind=0;static FilesFormat=null;static FormatSeparator=0;static HtmlFormat=null;static LeaveKind=0;static OverKind=0;static RecordSeparator=0;static TextFormat=null;static UriListFormat=null;static ParseFormats(e){if(!e)return ie("System.String[]",Kl);let t=oe("System.Collections.Generic.List<System.String>|System.Collections.Generic.IReadOnlyList<System.String>",null),r=An(ne("System.StringComparer"),"System.Collections.Generic.HashSet<System.String>",null,"$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),i=ke(e,31,0);for(let a=0;a<s(i).length;a++){let o=I(i,a,!1);s(o).length&&O(r,o,"System.String")&&re(t,o)}return t}static FromEffectAllowed(e){switch(wr(e??"")){case"none":return 0;case"copy":return 1;case"copylink":return 5;case"copymove":return 3;case"link":return 4;case"linkmove":return 6;case"move":return 2;case"all":case"uninitialized":return n.AllEffects;default:return n.AllEffects}}static Sanitize(e,t){return e&t&n.AllEffects}static ToDropEffectName(e){return e&1?"copy":e&2?"move":e&4?"link":"none"}static ToModifiers(e){return e&31}static DecodeFormatOnly(e){let t=new pi,r=n.ParseFormats(e),i=typeof s(r).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator=="function"?r.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__string$GetEnumerator():de(r);{let a=null;try{for(;typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():pe(i);){let o=typeof s(i).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerator_601__string$get_Current():me(i);ji(t.get_Custom(),o,ie("System.Byte[]",Yl),"System.String")}return t}catch(o){throw a=H(o),o}finally{(i??null)!==null&&(typeof i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?i.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(i)),a!==null&&q(a)}}}static DecodeDrop(e,t,r,i,a){let o=new pi;t&&o.set_Text(t),r&&o.set_Html(r);let l=n.ParseUriList(i);o.set_Uris(l);let c=n.ParseCustom(a),f=typeof s(c).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator=="function"?c.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEnumerable_601__System_2ECollections_2EGeneric_2EKeyValuePair_602_3Cstring_2Cstring_3E$GetEnumerator():de(c);{let u=null;try{for(;typeof s(f).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():pe(f);){let m=me(f);switch(ti(m)){case"text/plain":case"text/html":case"text/uri-list":case"Files":continue}ji(o.get_Custom(),ti(m),ga(ha(),la(m)),"System.String")}return o}catch(m){throw u=H(m),m}finally{(f??null)!==null&&(typeof f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?f.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(f)),u!==null&&q(u)}}}static ParseUriList(e){let t=b(()=>r,o=>{r=o}),r;if(!e)return ie("System.Uri[]",Xl);let i=oe("System.Collections.Generic.List<System.Uri>",null),a=ke(e,10,0);for(let o=0;o<s(a).length;o++){let l=ct(I(a,o,!1));s(l).length&&l.charCodeAt(0)!==35&&Ss(l,1,t)&&!Ze(ws(r),"file",5)&&re(i,r)}return i}static ParseCustom(e){let t,r,i=oe("System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<System.String, System.String>>","System.Collections.Generic.KeyValuePair<System.String, System.String>");if(!e)return i;let a=ke(e,10,0);for(let o=0;o<s(a).length;o++){let l=I(a,o,!1);if(!s(l).length)continue;let c=Qt(l,31);if((c|0)>0){{let f=k(u=>_(u,"System.FormatException")!==null?0:-1);try{try{t=dn(Ee(l,0,c)),r=dn(vr(l,c+1|0))}finally{B(f)}}catch(u){if(L(f,u)===0)continue;throw u}}s(t).length&&re(i,sa(t,r))}}return i}};A(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,[],[],[["[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",Be,[["AllEffects","AllEffects",!1]]]],["../Platform/DragDrop.js"],()=>{(()=>{try{Fe(new URL("./AwAUI/Browser/BrowserDragCodec.js",import.meta.url).href,"[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",()=>{Be.AllEffects=7})}catch(n){throw Ne("[AwAUI.Browser]AwAUI.Browser.BrowserDragCodec",n)}})()});function Kl(n){return Ae(R(null,n,"System.String",null),["System.Collections.Generic.IReadOnlyList<System.String>"])}function Yl(n){return R(j(Uint8Array),n,"System.Byte",null)}function Xl(n){return R(null,n,"System.Uri",null)}var Mn=class n extends di{constructor(e){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager","[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserNativeViewHostManager"),this._slots=Jt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserNativeViewSlot>"),di.prototype.$ctor.call(this),this._window=e}_inTransaction=!1;_slots=null;_window=null;BeginLayoutTransaction(){this._inTransaction=!0}EndLayoutTransaction(){if(this._inTransaction&&(this._inTransaction=!1,!!s(this._window).get_CanvasHandle())){let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{ms(s(this._window).get_Handle())}finally{B(e)}}catch(t){if(L(e,t)!==0)throw t}}}HandleFocus(e,t){let r;se(s(this)._slots,e,b(()=>r,i=>{r=i}),null,"System.Int32")&&(t?s(r).get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeFocused():s(r).get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EINativeViewSlotEvents$OnNativeBlurred())}};A(new URL("./AwAUI/Browser/BrowserNativeViewHost.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNativeViewHostManager",Mn.prototype,null,[],!1]],[],[],["../Platform/NativeViewHost.js"],null);var Wn=class{ToString(){return s(this.get_Path()).length<=0?this.get_Name():this.get_Path()}$ctor(){}},Nn=class{ToString(){return s(this.get_Path()).length<=0?this.get_Name():this.get_Path()}$ctor(){}},zn=class{$ctor(){}};var Hn=class{static FieldSeparator=0;static RecordSeparator=0;static Parse(e){let t=b(()=>i,u=>{i=u|0}),r=b(()=>a,u=>{a=u}),i,a,o,l,c=oe("System.Collections.Generic.List<[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry>","[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry");if(!e)return c;let f=ke(e,10,0);for(let u=0;u<s(f).length;u++){let m=I(f,u,!1);if(!s(m).length)continue;let g=ke(m,31,0);if(s(g).length>=5&&va(I(g,0,!1),7,te("System.Globalization.CultureInfo|System.IFormatProvider"),t)&&(i|0)>0){let p=Sa(I(g,2,!1),7,te("System.Globalization.CultureInfo|System.IFormatProvider"),r)?a:-1n;{let h=k(w=>_(w,"System.FormatException")!==null?0:-1);try{try{o=dn(I(g,1,!1)),l=dn(I(g,3,!1))}finally{B(h)}}catch(w){if(L(h,w)===0)continue;throw w}}re(c,rt.$new(i,o,p,l,I(g,4,!1)==="1",I(g,4,!1)==="directory"))}}return c}},rt=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.BrowserStorageEntry")}$backing$Handle=0;$backing$IsFolder=!1;$backing$Name=null;$backing$Size=0n;$backing$Type=null;$backing$Writable=!1;static $copy(e,t){return t??=new n,t.$backing$Handle=e.$backing$Handle,t.$backing$IsFolder=e.$backing$IsFolder,t.$backing$Name=e.$backing$Name,t.$backing$Size=e.$backing$Size,t.$backing$Type=e.$backing$Type,t.$backing$Writable=e.$backing$Writable,t}$fieldsEqual(e){return!(!$(this.$backing$Handle,e.$backing$Handle,"System.Int32")||!$(this.$backing$Name,e.$backing$Name,"System.String")||!$(this.$backing$Size,e.$backing$Size,"System.Int64")||!$(this.$backing$Type,e.$backing$Type,"System.String")||!$(this.$backing$Writable,e.$backing$Writable,"System.Boolean")||!$(this.$backing$IsFolder,e.$backing$IsFolder,"System.Boolean"))}$hashCode(){return Z(this.$backing$Handle,"System.Int32")}static $new(e,t,r,i,a,o){let l=new n;return l.$ctor(e,t,r,i,a,o),l}$ctor(e,t,r,i,a,o){this.$backing$Handle=e|0,this.$backing$Name=t??"",this.$backing$Size=r,this.$backing$Type=i??"",this.$backing$Writable=!!a,this.$backing$IsFolder=!!o}get_Handle(){return this.$backing$Handle}get_Name(){return this.$backing$Name}get_Size(){return this.$backing$Size}get_Type(){return this.$backing$Type}get_Writable(){return this.$backing$Writable}get_IsFolder(){return this.$backing$IsFolder}};A(new URL("./AwAUI/Browser/BrowserStorageCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageEntry",rt.prototype,rt.$copy,["$backing$Size"],!1]],[],[],[],null);var qn=class n extends Wn{constructor(e){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile","[AwAUI.Platform]AwAUI.Platform.StorageFile","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageFile"),Wn.prototype.$ctor.call(this),this._handle=e.get().get_Handle()|0,this._name=e.get().get_Name();let t=Zt(e.get().get_Type())?null:e.get().get_Type();this.$backing$ContentType=t,this._writable=!!e.get().get_Writable(),this._size=e.get().get_Size()}$backing$ContentType=null;_handle=0;_name=null;_size=0n;_writable=!1;get_Name(){return this._name}get_Path(){return""}$objectString(){return this.ToString()}},Nr=class n extends Nn{constructor(e){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder","[AwAUI.Platform]AwAUI.Platform.StorageFolder","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageFolder",["_3Centry_3EP"]);let t=d(e);this._3Centry_3EP=d(t,this._3Centry_3EP),Nn.prototype.$ctor.call(this)}_3Centry_3EP=new rt;_children=null;get_Name(){return this._3Centry_3EP.get_Name()}get_Path(){return""}$objectString(){return this.ToString()}},gt=class n extends zn{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider","[AwAUI.Platform]AwAUI.Platform.StorageProvider","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserStorageProvider"),zn.prototype.$ctor.call(this)}static MaxFileBytes=0n;static Parse(e){let t=b(()=>r,l=>{r=d(l,r)}),r=new rt;if(!e)return ie("[AwAUI.Platform]AwAUI.Platform.StorageFile[]",Ql);let i=Hn.Parse(e),a=$r(T(i),"System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),o=de(i);{let l=null;try{for(;typeof s(o).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?o.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():pe(o);)r=d(me(o),r),r.get_IsFolder()||re(a,new qn(t));return a}catch(c){throw l=H(c),c}finally{(o??null)!==null&&(typeof o.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?o.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(o)),l!==null&&q(l)}}}static ReadDrop(e,t){let r=b(()=>i,c=>{i=d(c,i)}),i=new rt;if(!t)return;let a=oe("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFile>",null),o=oe("System.Collections.Generic.List<[AwAUI.Platform]AwAUI.Platform.StorageFolder>",null),l=de(Hn.Parse(t));{let c=null;try{for(;typeof s(l).$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EIEnumerator$MoveNext():pe(l);)i=d(me(l),i),i.get_IsFolder()?re(o,new Nr(d(i))):re(a,new qn(r))}catch(f){throw c=H(f),f}finally{(l??null)!==null&&(typeof l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose=="function"?l.$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose():fe(l)),c!==null&&q(c)}}s(e).set_Files(a),e.set_Folders(o)}};A(new URL("./AwAUI/Browser/BrowserStorageProvider.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFile",qn.prototype,null,["_size"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageFolder",Nr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserStorageProvider",gt.prototype,null,[],!1]],[],[],["../Platform/StorageProvider.js","./BrowserStorageCodec.js"],null);function Ql(n){return R(null,n,"[AwAUI.Platform]AwAUI.Platform.StorageFile",null)}var jn=class n extends vn{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard","[AwAUI.Platform]AwAUI.Platform.Clipboard","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserClipboard"),vn.prototype.$ctor.call(this)}static MaxImagePixels=0n;$backing$CopyHandler=null;Pasted=null;GetTextAsync$4b86487c87973d04(){let e=new Vn;return e.$builder=It(),e.$state=-1,Tt(V(b(()=>e,t=>{e=d(t,e)}),"$builder",t=>K(t,"$builder",()=>t.get().$builder,r=>{t.get().$builder=r}),!0),e,t=>t.MoveNext()),kt(Et(e.$builder),"System.Threading.Tasks.Task<System.String>")}SetTextAsync$ebdb32b759a7619a(e){let t=new Kn;return t.$builder=It(),t.text=e,t.$state=-1,Tt(V(b(()=>t,r=>{t=d(r,t)}),"$builder",r=>K(r,"$builder",()=>r.get().$builder,i=>{r.get().$builder=i}),!0),t,r=>r.MoveNext()),kt(Et(t.$builder),"System.Threading.Tasks.Task<System.Boolean>")}get_CopyHandler(){return this.$backing$CopyHandler}RaisePasted(e,t){let r=this.Pasted;return(r??null)===null?0:(r(e,t),1)}},Vn=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3")}$awaiter1=null;$builder=null;$state=0;static $copy(e,t){return t??=new n,t.$awaiter1=e.$awaiter1,t.$builder=e.$builder,t.$state=e.$state,t}$fieldsEqual(e){return!(!$(this.$state,e.$state,"System.Int32")||!$(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.String>")||!$(this.$awaiter1,e.$awaiter1,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.String>"))}$hashCode(){return Z(this.$state,"System.Int32")}MoveNext(){let e,t,r=this.$state;{let i=k(a=>1);try{try{{let a=k(o=>{try{if((()=>{let l=_(o,"System.Exception");return l!==null&&_(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=Ct(St(cs(),1)),!Ut(t)){this.$state=0,this.$awaiter1=t,vt(V(K(this,null,()=>this,l=>{d(l,this)}),"$builder",l=>K(l,"$builder",()=>l.get().$builder,c=>{l.get().$builder=c}),!0),b(()=>t,l=>{t=l}),this,l=>l.MoveNext());return}}else t=this.$awaiter1,this.$awaiter1=null,this.$state=-1;let o=xt(t);e=o?vn.LimitLength(o,16777216):null}finally{B(a)}}catch(o){if(L(a,o)===0)e=null;else throw o}}}finally{B(i)}}catch(a){if(L(i,a)===1){let l=a;this.$state=-2,Pt(this.$builder,l);return}else throw a}}this.$state=-2,Rt(this.$builder,e)}},Kn=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4")}$awaiter1=null;$builder=null;$state=0;text=null;static $copy(e,t){return t??=new n,t.$awaiter1=e.$awaiter1,t.$builder=e.$builder,t.$state=e.$state,t.text=e.text,t}$fieldsEqual(e){return!(!$(this.$state,e.$state,"System.Int32")||!$(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Boolean>")||!$(this.text,e.text,"System.String")||!$(this.$awaiter1,e.$awaiter1,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable`1/ConfiguredTaskAwaiter<System.Boolean>"))}$hashCode(){return Z(this.$state,"System.Int32")}MoveNext(){let e,t,r=this.$state;{let i=k(a=>1);try{try{if(r&&(this.text??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"text");{let a=k(o=>{try{if((()=>{let l=_(o,"System.Exception");return l!==null&&_(l,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{if(r){if(t=Ct(St(us(vn.LimitLength(this.text,16777216)),1)),!Ut(t)){this.$state=0,this.$awaiter1=t,vt(V(K(this,null,()=>this,o=>{d(o,this)}),"$builder",o=>K(o,"$builder",()=>o.get().$builder,l=>{o.get().$builder=l}),!0),b(()=>t,o=>{t=o}),this,o=>o.MoveNext());return}}else t=this.$awaiter1,this.$awaiter1=null,this.$state=-1;e=xt(t)}finally{B(a)}}catch(o){if(L(a,o)===0)e=0;else throw o}}}finally{B(i)}}catch(a){if(L(i,a)===1){let l=a;this.$state=-2,Pt(this.$builder,l);return}else throw a}}this.$state=-2,Rt(V(K(this,null,()=>this,i=>{d(i,this)}),"$builder",i=>K(i,"$builder",()=>i.get().$builder,a=>{i.get().$builder=a}),!0),!!e)}},Yn=class n extends gi{constructor(e,t){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput","[AwAUI.Platform]AwAUI.Platform.TextInputMethod","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserTextInput"),gi.prototype.$ctor.call(this),this._owner=e,this._tracker=t}CompositionChanged=null;_enabled=!1;_owner=null;_tracker=null;get_HandlesClipboardShortcuts(){return 1}OnClientChanged(e,t){s(this._tracker).get_IsComposing()&&this.ResetComposition(),(t??null)===null&&this._enabled&&this.Hide()}NotifyStateChanged(){let e=this.get_Client();(e??null)!==null&&this.SetCaretRect(d(e.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$GetCaretRect()))}ResetComposition(){s(this._owner).get_IsClosed()||(ts(s(this._owner).get_Handle()),s(this._tracker).Reset())}Show(){s(this._owner).get_IsClosed()||(this._enabled=!0,Oi(s(this._owner).get_Handle(),!0),es(s(this._owner).get_Handle()))}Hide(){s(this._owner).get_IsClosed()||(this._enabled=!1,Oi(s(this._owner).get_Handle(),!1))}SetCaretRect(e){if(!s(this._owner).get_IsClosed()){let t=s(this._owner).get_Handle(),r=e.get_X(),i=e.get_Y(),a=e.get_Width(),o=e.get_Height();ns(t,r,i,a,o)}}OnComposition(e){let t,r;(a=>{try{return r=Yi(this.CompositionChanged,!1,!1,!1,a),t=d(e.get()),s(r)(_e.$toObject(t))}catch(o){if(o===a)return null;throw o}})({});let i=this.get_Client();if((i??null)!==null)switch(e.get().get_Kind()|0){case 1:{let a=e.get().get_Text(),o=et.$new(e.get().get_SelectionStart(),e.get().get_SelectionEnd());i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$SetComposition(a,o);break}case 2:if(!s(e.get().get_Text()).length){let o=new et;i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$SetComposition("",o)}}}};A(new URL("./AwAUI/Browser/BrowserTextInput.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard",jn.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<GetTextAsync>d__3",Vn.prototype,Vn.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserClipboard/<SetTextAsync>d__4",Kn.prototype,Kn.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserTextInput",Yn.prototype,null,[],!1]],[],[],["../Platform/Clipboard.js","../Platform/TextInput.js","./TextComposition.js"],null);var zr=class{static ComputePwaTitleBarInsets(e,t,r,i,a,o){if(!e||a<=0||o<=0||t<=0)return d(ce.get_Zero());let l=globalThis.Math.fround(W.Max$7b170c519a44d1bf(0,r)),c=globalThis.Math.fround(W.Max$7b170c519a44d1bf(0,i+o)),f=globalThis.Math.fround(W.Max$7b170c519a44d1bf(0,t-(r+a)));return ce.$new$cbccfd849f571aff(l,c,f,0)}};A(new URL("./AwAUI/Browser/BrowserWindowChromeLogic.js",import.meta.url).href,[],[],[],["../Platform/WindowLifecycle.js"],null);var Le=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.CanvasMetrics>","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.CanvasMetrics")}static MaxLogicalDimension=0;static MaxPixelArea=0n;static MaxPixelDimension=0;static MaxScale=0;static MinScale=0;$backing$ClientSize=new bn;$backing$PixelSize=new Ue;$backing$Scale=0;static $copy(e,t){return t??=new n,t.$backing$ClientSize=d(e.$backing$ClientSize,t.$backing$ClientSize),t.$backing$PixelSize=d(e.$backing$PixelSize,t.$backing$PixelSize),t.$backing$Scale=e.$backing$Scale,t}static $new(e,t,r){let i=new n;return i.$ctor(e,t,r),i}$ctor(e,t,r){this.$backing$ClientSize=d(e,this.$backing$ClientSize),this.$backing$Scale=t,this.$backing$PixelSize=d(r,this.$backing$PixelSize)}get_ClientSize(){return d(this.$backing$ClientSize)}get_Scale(){return this.$backing$Scale}get_PixelSize(){return d(this.$backing$PixelSize)}static Compute(e,t,r,i,a){let o,l,c=z.Sanitize(r,.25,8,1),f=z.Sanitize(e,0,1e6,0),u=z.Sanitize(t,0,1e6,0);if(globalThis.Math.fround(f)<=0&&(f=0),globalThis.Math.fround(u)<=0&&(u=0),z.IsFinite(i)&&z.IsFinite(a)&&f>0&&u>0&&n.Agrees(i,f*c)&&n.Agrees(a,u*c)?(o=W.Round$f90e3e42924eccbf(i),l=W.Round$f90e3e42924eccbf(a)):(o=W.Round$f90e3e42924eccbf(f*c),l=W.Round$f90e3e42924eccbf(u*c)),f>0&&o<1&&(o=1),u>0&&l<1&&(l=1),f<=0||u<=0)return n.$new(bn.$new(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,Ue.$new(0,0));let m=1;if(o>16384&&(m=W.Min$2b8d95d2fa456cb4(m,16384/o)),l>16384&&(m=W.Min$2b8d95d2fa456cb4(m,16384/l)),o*l*m*m>33554432&&(m=W.Min$2b8d95d2fa456cb4(m,globalThis.Math.sqrt(33554432/(o*l)))),m<1){let g=o*m;o=W.Max$7b170c519a44d1bf(1,globalThis.Math.floor(g));let p=l*m;l=W.Max$7b170c519a44d1bf(1,globalThis.Math.floor(p)),c*=m}return n.$new(bn.$new(globalThis.Math.fround(f),globalThis.Math.fround(u)),c,Ue.$new(globalThis.Math.min(globalThis.Math.max(o,-2147483648),2147483647)|0,globalThis.Math.min(globalThis.Math.max(l,-2147483648),2147483647)|0))}static Agrees(e,t){if(e>=1){let r=e-t;return globalThis.Math.abs(r)<=W.Max$7b170c519a44d1bf(2,t*.01)?1:0}else return 0}Equals$682da692(e){return bn.op_Equality(d(this.get_ClientSize()),d(e.get_ClientSize()))&&Aa(this.get_Scale(),e.get_Scale())?Ue.op_Equality(d(this.get_PixelSize()),d(e.get_PixelSize())):0}Equals(e){let t=new n,r=_(e,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics");return r!==null&&(t=J(r,"[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",!0),1)?this.Equals$682da692(d(t)):0}GetHashCode(){let t=d(this.get_ClientSize()).GetHashCode(),r=this.get_Scale(),i=Ji(r),a=d(this.get_PixelSize());return pt.Combine$b6ac767721be9df1(t,i,a.GetHashCode())}static op_Equality(e,t){return e.Equals$682da692(d(t))}ToString(){let e=R(null,3,"System.Object",[xe("[AwAUI.Foundation]AwAUI.Size",this.get_ClientSize(),!0),xe("System.Double",this.get_Scale(),!0),xe("[AwAUI.Foundation]AwAUI.PixelSize",this.get_PixelSize(),!0)]);return ia.Invariant(aa.Create("{0} @{1} \u2192 {2}",e))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}$v$System_2EPrivate_2ECoreLib_System_2EObject$Equals(e){return this.Equals(e)}$v$System_2EPrivate_2ECoreLib_System_2EObject$GetHashCode(){return this.GetHashCode()}};A(new URL("./AwAUI/Browser/CanvasMetrics.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.CanvasMetrics",Le.prototype,Le.$copy,[],!1]],[],[],["../HashCodeCompat.js","../Pixels.js","../Size.js","./DomProtocol.js"],null);var Hr=class{static Copy(e){let t=Bt(s(e).get_Width(),4),r=R(j(Uint8Array),Bt(t,e.get_Height()),"System.Byte",null);for(let i=0;i<(s(e).get_Height()|0);i++)hr(s(e).GetRow(i),qt(r,Math.imul(i,t),t,null));return r}};var Xn=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.FrameScheduler","System.Object"],n.prototype,null,"AwAUI.Browser.FrameScheduler"),this._lastFrameMs=-1/0,this.$backing$Visible=!0}$backing$CallbackPending=!1;$backing$CallbacksReceived=0n;$backing$Closed=!1;$backing$FrameRequested=!1;$backing$FramesDelivered=0n;$backing$Visible=!1;_lastFrameMs=0;get_FrameRequested(){return this.$backing$FrameRequested}set_FrameRequested(e){this.$backing$FrameRequested=!!e}get_CallbackPending(){return this.$backing$CallbackPending}set_CallbackPending(e){this.$backing$CallbackPending=!!e}get_Visible(){return this.$backing$Visible}set_Visible(e){this.$backing$Visible=!!e}get_Closed(){return this.$backing$Closed}set_Closed(e){this.$backing$Closed=!!e}get_CallbacksReceived(){return this.$backing$CallbacksReceived}set_CallbacksReceived(e){this.$backing$CallbacksReceived=e}get_FramesDelivered(){return this.$backing$FramesDelivered}set_FramesDelivered(e){this.$backing$FramesDelivered=e}Request(){return this.set_FrameRequested(1),this.TrySchedule()}OnAnimationFrame(e,t){return this.set_CallbacksReceived(BigInt.asIntN(64,this.get_CallbacksReceived()+1n)),this.set_CallbackPending(0),t.set(Qe.Zero),this.get_Closed()||!this.get_Visible()||!this.get_FrameRequested()?0:(this.set_FrameRequested(0),z.IsFinite(e)||(e=this._lastFrameMs>0?this._lastFrameMs:0),e<this._lastFrameMs&&(e=this._lastFrameMs),this._lastFrameMs=e,t.set(z.ToTimeSpan(e)),this.set_FramesDelivered(BigInt.asIntN(64,this.get_FramesDelivered()+1n)),1)}SetVisible(e){return(e|0)===(this.get_Visible()|0)?0:(this.set_Visible(e),e?this.TrySchedule()?1:0:this.get_CallbackPending()?(this.set_CallbackPending(0),2):0)}Close(){this.set_Closed(1),this.set_FrameRequested(0);let e=this.get_CallbackPending();return this.set_CallbackPending(0),e}TrySchedule(){return this.get_Closed()||!this.get_Visible()||this.get_CallbackPending()||!this.get_FrameRequested()?0:(this.set_CallbackPending(1),1)}};A(new URL("./AwAUI/Browser/FrameScheduler.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.FrameScheduler",Xn.prototype,null,["$backing$CallbacksReceived","$backing$FramesDelivered"],!1]],[],[],["./DomProtocol.js"],null);var qr=class{static ToCss(e){switch(e|0){case 1:return"text";case 2:return"pointer";case 3:return"crosshair";case 4:return"ew-resize";case 5:return"ns-resize";case 9:return"nwse-resize";case 10:return"nesw-resize";case 6:return"wait";case 7:return"not-allowed";case 8:return"none";case 11:return"move";default:return"default"}}},jr=class n{static UnpremultiplyRgba(e,t){if((he(t)|0)<(he(e)|0))throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Destination is too small.",null,"destination");let r=he(e)&-4;for(let i=0;i<r;i=i+4|0){let a=Q(e,i+3|0).get();switch(a|0){case 255:{let o=Q(t,i),l=Q(e,i).get();o.set(l|0);let c=Q(t,i+1|0),f=Q(e,i+1|0).get();c.set(f|0);let u=Q(t,i+2|0),m=Q(e,i+2|0).get();u.set(m|0),Q(t,i+3|0).set(255);break}case 0:Q(t,i).set(0),Q(t,i+1|0).set(0),Q(t,i+2|0).set(0),Q(t,i+3|0).set(0);break;default:{let o=a>>1,l=Q(t,i),c=n.Unpremultiply(Q(e,i).get(),a,o);l.set(c);let f=Q(t,i+1|0),u=n.Unpremultiply(Q(e,i+1|0).get(),a,o);f.set(u);let m=Q(t,i+2|0),g=n.Unpremultiply(Q(e,i+2|0).get(),a,o);m.set(g),Q(t,i+3|0).set(a|0)}}}}static Unpremultiply(e,t,r){let i=ba(e*255+r|0,t);return i<=255?i&255:255}};var gn=class{static FirstLocaleHint(e){return(e??null)===null||((typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyCollection_601__string$get_Count():T(e))|0)<=0||Zt(typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(0):F(e,0))?null:typeof e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item=="function"?e.$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIReadOnlyList_601__string$get_Item(0):F(e,0)}static InputModeFor(e){if(e.get().get_InputMode())switch(e.get().get_InputMode()|0){case 1:return"none";case 3:return"decimal";case 4:return"numeric";case 5:return"tel";case 6:return"search";case 7:return"email";case 8:return"url";default:return"text"}if(e.get().get_Multiline())return"text";switch(e.get().get_ContentType()|0){case 2:return"numeric";case 3:return"email";case 4:return"url";case 5:return"search";case 6:return"tel";default:return"text"}}static EnterKeyHintFor(e){switch(e.get().get_ReturnKeyType()|0){case 1:return"done";case 2:return"go";case 3:return"next";case 4:return"previous";case 5:return"enter";case 6:return"search";case 7:return"send";default:return null}}};var Qn=class n extends ye{constructor(e,t,r,i,a){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow","[AwAUI.Browser]AwAUI.Browser.ITextInputSink","[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface","[AwAUI.Platform]AwAUI.Platform.WindowImpl","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow",["_metrics","_safeArea","_titleBarColor","_titleBarInsets"]),this._scheduler=new Xn,this._lastPreciseWheelMs=-1/0,this._cursor="default",this._activated=!0,ye.prototype.$ctor.call(this),this._platform=e,this.$backing$Handle=t|0,this.$backing$CanvasId=r,this._options=i;let o=d(a.get().get_Metrics());this._metrics=d(o,this._metrics),this._alpha=!!a.get().get_Alpha();let l=this._scheduler,c=a.get().get_Visible();s(l).SetVisible(c),this._surface=new Vr(this),this._composition=new fn(this),this._textInput=new Yn(this,this._composition);let f=this._textInput,u=Ht(this,Cs,"[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",2,1);s(f).add_ClientChanged(u);{let m=k(g=>{try{if((()=>{let p=_(g,"System.Exception");return p!==null&&_(p,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this._activated=!!Wo();let g=No()?3:0;this._windowState=g;let p=d(this.ReadSafeArea());this._safeArea=d(p,this._safeArea);let h=d(n.ReadPwaTitleBarInsets());this._titleBarInsets=d(h,this._titleBarInsets)}finally{B(m)}}catch(g){if(L(m,g)===0){this._activated=!0,this._windowState=0;let h=d(ce.get_Zero());this._safeArea=d(h,this._safeArea);let w=d(ce.get_Zero());this._titleBarInsets=d(w,this._titleBarInsets)}else throw g}}}$backing$CanvasId=null;$backing$CurrentKeyValue=null;$backing$Handle=0;$backing$LastPresentMilliseconds=0;$backing$PresentCount=0n;$backing$TotalPresentMilliseconds=0;_accessibility=null;_accessibilityCreated=!1;_activated=!1;_alpha=!1;_closed=!1;_composition=null;_cursor=null;_focused=!1;_lastPreciseWheelMs=0;_lifecycle=0;_metrics=new Le;_nativeViews=null;_options=null;_platform=null;_safeArea=new ce;_scheduler=null;_softwareContext=0;_surface=null;_textInput=null;_theme=0;_titleBarColor=null;_titleBarInsets=new ce;_windowState=0;get_Handle(){return s(this).$backing$Handle}get_CanvasHandle(){return this._closed?0:this.get_Handle()}get_Surface(){return this._surface}get_ClientSize(){return d(this._metrics.get_ClientSize())}get_RenderScale(){return this._metrics.get_Scale()}get_TextInput(){return s(this)._textInput}get_Clipboard(){return s(this._platform).get_Clipboard()}get_StorageProvider(){return s(this._platform).get_StorageProvider()}get_Launcher(){return s(this._platform).get_Launcher()}get_Accessibility(){if(!this._accessibilityCreated){this._accessibilityCreated=!0;let e=Fn.TryCreate(this.get_Handle());this._accessibility=e}return this._accessibility}get_WindowState(){return this._windowState}Activate(){if(!this._closed){let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{zo(this.get_Handle())}finally{B(e)}}catch(t){if(L(e,t)!==0)throw t}}}get_SafeAreaInsets(){return d(this._safeArea)}get_TitleBarInsets(){return d(this._titleBarInsets)}get_Capabilities(){return 393216|(this._alpha?512:0)|(ce.op_Inequality(d(this._titleBarInsets),d(ce.get_Zero()))?32768:0)}get_IsClosed(){return this._closed}set_CurrentKeyValue(e){s(this).$backing$CurrentKeyValue=e}set_LastPresentMilliseconds(e){this.$backing$LastPresentMilliseconds=e}get_TotalPresentMilliseconds(){return this.$backing$TotalPresentMilliseconds}set_TotalPresentMilliseconds(e){this.$backing$TotalPresentMilliseconds=e}get_PresentCount(){return this.$backing$PresentCount}set_PresentCount(e){this.$backing$PresentCount=e}Show(){}Close(){if(!this._closed){let e=this.get_Events();if((e??null)!==null&&(e.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnCloseRequested()|0)===0)return;this._closed=!0,s(this._scheduler).Close()&&Gi(this.get_Handle()),s(this._composition).Reset();let t=this._accessibility;(t??null)===null||t.Dispose();let r=this.get_Handle(),i=s(this._options).get_OwnsCanvas();Go(r,!!i),s(this._platform).Remove(this),this.get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnClosed(),s(this._surface).Dispose()}}SetCursor(e){if(!this._closed){let t=qr.ToCss(e);(t??null)!==(this._cursor??null)&&(this._cursor=t,Oo(this.get_Handle(),t))}}RequestFrame(){if(!this._closed)if(s(s(this._platform).get_Dispatcher()).$i$AwAUI_2EFoundation_AwAUI_2EThreading_2EIDispatcher$CheckAccess())s(this._scheduler).Request()&&Fr(this.get_Handle());else{let e=s(this._platform).get_Dispatcher(),t=Ht(this,xs,"[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",1,0);s(e).$i$AwAUI_2EFoundation_AwAUI_2EThreading_2EIDispatcher$Post(t)}}GetFeature(){let e=_(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface");return t!==null?t:null}GetFeature$fc73d0a8dc68d0d7(){let e=_(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface");return t!==null?t:null}GetFeature$723f1de490b87252(){let e=_(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink");return t!==null?t:null}GetFeature$de2d2d99f9da276b(){let e=_(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface");return t!==null?t:null}GetFeature$c026395bb20468ae(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.DragSource");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.DragSource");return t!==null?t:null}GetFeature$bf8eeb44179a8fc3(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference");return e!==null?e:_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference")??J(_(s(this._platform).get_Preferences(),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference"),"[AwAUI.Platform]AwAUI.Platform.IAppearancePreference",!1)}GetFeature$3a283ca59c268180(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.IPlatformClock");return t!==null?t:null}GetFeature$1d7681655e003dfb(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference");return e!==null?e:_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference")??J(_(s(this._platform).get_Preferences(),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference"),"[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference",!1)}GetFeature$feff76b135454b0e(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.IWindowChrome");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowChrome");return t!==null?t:null}GetFeature$a1675d20c032ae2e(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(e!==null)return e;let t=_(n.prototype.get_TextInput.call(this),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager");if(t!==null)return t;if(!this._closed){let r=this._nativeViews;if((r??null)===null){let i=new Mn(this);this._nativeViews=i,r=i}return J(_(r,"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager"),"[AwAUI.Platform]AwAUI.Platform.NativeViewHostManager",!1)}return null}HandleNativeViewFocus(e,t){s(this)._closed||s(this)._nativeViews?.HandleFocus(e,t)}get_Client(){return s(n.prototype.get_TextInput.call(this)).get_Client()}EnsureSoftwarePresentation(){let e;if(!this._softwareContext){{let t=k(r=>{try{if((()=>{let i=_(r,"System.Exception");return i!==null&&_(i,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let r=this.get_Handle(),i=this._alpha;e=Mo(r,!!i)}finally{B(t)}}catch(r){if(L(t,r)===0)e=0;else throw r}}this._softwareContext=e?1:-1}return(this._softwareContext|0)>0?1:0}Present(e){let t;if(!this._closed&&!(s(this._options).get_WebGL()&&!this.EnsureSoftwarePresentation())){let r=e;this._alpha&&(r=s(this._surface).Unpremultiplied(e));let i=this.get_Handle(),a=Hr.Copy(r),o=s(r).get_Width(),l=s(r).get_Height();this.set_LastPresentMilliseconds(t=Fo(i,a,o,l)),this.set_TotalPresentMilliseconds(this.get_TotalPresentMilliseconds()+t),this.set_PresentCount(BigInt.asIntN(64,this.get_PresentCount()+1n))}}HandleAnimationFrame(e){let t=new Qe;s(s(this)._scheduler).OnAnimationFrame(e,b(()=>t,r=>{t=d(r,t)}))&&ye.prototype.get_Events.call(this)?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnFrame(d(t))}HandleResize(e,t,r,i,a){let o=new Le;if(!s(this)._closed&&(n.prototype.RefreshSafeArea.call(this),o=d(Le.Compute(e,t,r,i,a),o),!Le.op_Equality(d(o),d(s(this)._metrics)))){let l=d(o);Er(s(this),"_metrics",l),this.get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnResized(d(o.get_ClientSize()),o.get_Scale()),this.RequestFrame()}}HandlePointer(e){let t=b(()=>r,i=>{r=d(i,r)}),r=new Ft;!s(this)._closed&&pn.TryTranslate(e,d(this.get_ClientSize()),t)&&ye.prototype.get_Events.call(this)?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnPointer(t)}HandleWheel(e){let t=new Ft;s(this)._closed||(t=d(pn.TranslateWheel$76f36d8556761d33(e,d(s(this).get_ClientSize()),V(this,"_lastPreciseWheelMs",Zl)),t),this.get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnPointer(b(()=>t,r=>{t=d(r,t)})))}HandleGesture(e){let t=new Gt;s(this)._closed||(t=d(pn.TranslateGesture(e,d(s(this).get_ClientSize())),t),_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowGestureEvents")?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowGestureEvents$OnGesture(b(()=>t,r=>{t=d(r,t)})))}HandleDrag(e,t,r,i,a,o,l,c,f,u,m){let g,p;if(s(this)._closed)return"none";let h=_(ye.prototype.get_Events.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowDragDropEvents");if(h===null)return"none";switch(e|0){case 2:return h.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowDragDropEvents$OnDragLeave(),"none";case 3:g=Be.DecodeDrop(o,l,c,f,u);break;default:g=Be.DecodeFormatOnly(o)}(e|0)===3&&gt.ReadDrop(g,m);let w=Be.FromEffectAllowed(i),S=new Ha(g,yr.$new(globalThis.Math.fround(t),globalThis.Math.fround(r)),w,Be.ToModifiers(a));switch(e|0){case 0:p=h.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowDragDropEvents$OnDragEnter(S);break;case 1:p=h.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowDragDropEvents$OnDragOver(S);break;case 3:p=h.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowDragDropEvents$OnDrop(S);break;default:p=0}return Be.ToDropEffectName(Be.Sanitize(p,w))}HandleKey(e,t,r,i,a,o,l,c){let f=new nn;if(s(this)._closed)return 0;let u=ue.ToPhysicalKey(t),m=ue.ToModifiers(a),g=ue.ToLogicalKey(r);if(mn.ShouldForward(l,i)){n.prototype.set_CurrentKeyValue.call(this,g);{let p=null;try{let h=ye.prototype.get_Events.call(this);(h??null)!==null&&(f=d(nn.$new$c93498b4b36337b1(e?0:1,u,ue.ToKeyModifiers(a,g),o&e,i,d(z.ToTimeSpan(c)),g),f),h.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnKey(b(()=>f,w=>{f=d(w,f)})))}catch(h){throw p=H(h),h}finally{n.prototype.set_CurrentKeyValue.call(this,null),p!==null&&q(p)}}}return mn.ShouldPreventDefault(u,m,l,i,r,(a&16)!==0?1:0)}HandleBeforeInput(e,t,r){let i=b(()=>a,c=>{a=d(c,a)}),a=new nn;if(s(this)._closed)return 0;let o=n.prototype.get_Client.call(this),l=nt.Classify(e,r,(o??null)!==null?1:0);switch(l|0){case 2:n.prototype.HandleText.call(this,t);break;case 3:case 4:(o??null)!==null&&n.DeleteAroundCaret(o,(l|0)===3?1:0);break;case 5:{let c=d(z.ToTimeSpan(Lo())),f=ye.prototype.get_Events.call(this);if((f??null)!==null&&(a=d(nn.$new$c93498b4b36337b1(0,37,0,0,13,d(c),"Enter"),a),f.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnKey(i)),!s(this)._closed){let u=ye.prototype.get_Events.call(this);(u??null)!==null&&(a=d(nn.$new$c93498b4b36337b1(1,37,0,0,13,d(c),"Enter"),a),u.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnKey(i))}break}}return(l|0)!==0?1:0}static DeleteAroundCaret(e,t){let r=d(s(e).$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Selection()),i=e.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Length(),a=et.$new(W.Max$23282dbc94dbd584(0,r.get_Start()-2|0),r.get_Start()),o=e.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$GetText(a),l=et.$new(r.get_End(),W.Min$691e80704494fe75(i,r.get_End()+2|0)),c=e.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$GetText(l),f=d(nt.DeletionRange(d(r),i,t,o,c));if(!f.get_IsEmpty()){let u=d(f);s(e).$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$ReplaceRange(u,"")}}HandleText(e){if(s(this)._closed)return;let t=nt.SanitizeCommit(e);if(s(t).length){let r=n.prototype.get_Client.call(this);(r??null)!==null?r.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$Commit(t):ye.prototype.get_Events.call(this)?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnTextInput(t)}}HandleComposition(e,t,r,i){s(this)._closed||s(s(this)._composition).Handle(e,t,r,i)}ApplyTextInputOptions(){let e=b(()=>t,r=>{t=d(r,t)}),t=new hi;if(!this._closed){let r=s(this._textInput).get_Client();if((r??null)!==null){t=d(r.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Options(),t);let i=this.get_Handle(),a=gn.FirstLocaleHint(t.get_LocaleHints()),o=gn.InputModeFor(e),l=gn.EnterKeyHintFor(e);Mi(i,a,o,l)}else Mi(this.get_Handle(),null,"text",null)}}HandleFocus(e){!s(this)._closed&&(e|0)!==(this._focused|0)&&(s(this)._focused=!!e,this.get_Events()?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnFocusChanged(e))}HandleActivation(e){if(s(this)._closed||(e|0)===(this._activated|0))return;s(this)._activated=!!e;let t=_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents");t!==null&&(t.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowLifecycleEvents$OnActivated(e),t.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowLifecycleEvents$OnLifecycle(e?1:2))}HandleLifecycle(e){if(!s(this)._closed){(e|0)>=0&&(e|0)<=4||(e=0);let t=e;(t|0)!==(s(this)._lifecycle|0)&&(s(this)._lifecycle=t,_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowLifecycleEvents$OnLifecycle(t))}}HandleFullscreen(e){if(!s(this)._closed){let t=e?3:0;t!==(s(this)._windowState|0)&&(s(this)._windowState=t,_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowStateEvents")?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowStateEvents$OnWindowStateChanged(t))}}ReadSafeArea(){{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=Dt((r=>Array.isArray(r)?Float64Array.from(r):r)(Ho(n.prototype.get_Handle.call(this))),"System.Double[]",Es);return(t??null)!==null&&t.length>=4?ce.$new$cbccfd849f571aff(I(t,0,!1),I(t,1,!1),I(t,2,!1),I(t,3,!1)):d(ce.get_Zero())}finally{B(e)}}catch(t){if(L(e,t)===0)return d(ce.get_Zero());throw t}}}RefreshSafeArea(){let e=d(n.prototype.ReadSafeArea.call(this));if(ce.op_Inequality(d(e),d(s(this)._safeArea))){let r=d(e);Er(s(this),"_safeArea",r),_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowLifecycleEvents$OnSafeAreaChanged(d(e))}let t=d(n.ReadPwaTitleBarInsets());if(ce.op_Inequality(d(t),d(s(this)._titleBarInsets))){let r=d(t);Er(s(this),"_titleBarInsets",r),_(this.get_Events(),"[AwAUI.Platform]AwAUI.Platform.IWindowLifecycleEvents")?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowLifecycleEvents$OnTitleBarInsetsChanged(d(t))}}static ReadPwaTitleBarInsets(){{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=Dt((r=>Array.isArray(r)?Float64Array.from(r):r)(ps()),"System.Double[]",Es);return(t??null)!==null&&t.length>=5?d(zr.ComputePwaTitleBarInsets(1,I(t,0,!1),I(t,1,!1),I(t,2,!1),I(t,3,!1),I(t,4,!1))):d(ce.get_Zero())}finally{B(e)}}catch(t){if(L(e,t)===0)return d(ce.get_Zero());throw t}}}HandleVisibility(e){if(!s(this)._closed)switch(s(s(this)._scheduler).SetVisible(e)|0){case 1:Fr(n.prototype.get_Handle.call(this));break;case 2:Gi(n.prototype.get_Handle.call(this))}}HandlePaste(e,t){let r;if(s(this)._closed)return;let i=nt.SanitizeCommit(e),a=_(ye.prototype.get_Events.call(this),"[AwAUI.Platform]AwAUI.Platform.IWindowClipboardEvents");if(!(a!==null&&(r=gt.Parse(t),a.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowClipboardEvents$OnPaste(i,r)))&&s(i).length&&!s(s(s(this)._platform).get_Clipboard()).RaisePasted(this,i)){let o=n.prototype.get_Client.call(this);if((o??null)!==null){let l=d(o.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Selection());o.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$ReplaceRange(l,i)}else ye.prototype.get_Events.call(this)?.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIWindowEvents$OnTextInput(i)}}HandleCopy(e){let t=new hi;if(s(this)._closed)return null;let r=s(s(s(this)._platform).get_Clipboard()).get_CopyHandler();if((r??null)!==null)return r(this,!!e);let i=n.prototype.get_Client.call(this);if((i??null)===null)return null;let a=d(i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Selection());if(!a.get_IsEmpty()&&(t=d(i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$get_Options(),t),!t.get_IsPassword())){let o=d(a),l=i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$GetText(o);if(e){let c=d(a);i.$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EITextInputClient$ReplaceRange(c,"")}return l}return null}AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e){s(n.prototype.get_TextInput.call(this)).OnComposition(e)}AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e){this.HandleText(e)}$lambda$_2Ector$20_0(e){this.ApplyTextInputOptions()}$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnCommit(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnCommit(e)}$i$AwAUI_2EBrowser_AwAUI_2EBrowser_2EITextInputSink$OnComposition(e){return this.AwAUI_2EBrowser_2EITextInputSink_2EOnComposition(e)}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EIWebCanvasSurface$get_CanvasHandle(){return this.get_CanvasHandle()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Vr=class n extends fi{constructor(e){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface","[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface","System.IDisposable","[AwAUI.Graphics]AwAUI.Graphics.NativeSurface","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface"),fi.prototype.$ctor.call(this),this._owner=e}_framebuffer=null;_owner=null;_staging=null;get_Size(){return d(s(this._owner)._metrics.get_PixelSize())}get_Scale(){return s(this._owner)._metrics.get_Scale()}GetFeature(){return J(_(this,"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IFramebufferSurface",!1)??s(this._owner).GetFeature()}GetFeature$f5423e94ab8a784c(){return J(_(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareLcdTextSurface",!1)??s(this._owner).GetFeature$fc73d0a8dc68d0d7()}GetFeature$35cf7c1a55eeea29(){return J(_(this,"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink"),"[AwAUI.Graphics]AwAUI.Graphics.ISoftwareRasterTimingSink",!1)??s(this._owner).GetFeature$723f1de490b87252()}GetFeature$a9d29a463b545e87(){return J(_(this,"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface"),"[AwAUI.Graphics]AwAUI.Graphics.IWebCanvasSurface",!1)??s(this._owner).GetFeature$de2d2d99f9da276b()}Lock(){if(s(this._owner)._closed)throw s(Sr("BrowserWindow"));let e=d(this.get_Size());if(e.get_IsEmpty()&&e.$ctor(1,1),!((this._framebuffer??null)!==null&&!Ue.op_Inequality(d(s(this._framebuffer).get_Size()),d(e)))){let t=this._framebuffer;(t??null)===null||t.Dispose(),this._framebuffer=null;let r=mi.$new$64d951fd98557465(d(e),0);this._framebuffer=r}return new Kr(this._framebuffer,this._owner)}Unpremultiplied(e){if((this._staging??null)===null||Ue.op_Inequality(d(s(this._staging).get_Size()),d(s(e).get_Size()))){let r=this._staging;(r??null)===null||r.Dispose(),this._staging=null;let i=mi.$new$64d951fd98557465(d(s(e).get_Size()),0);this._staging=i}let t=Bt(s(e).get_RowBytes(),e.get_Height());return jr.UnpremultiplyRgba(ai(e.get_Address(),t,1,"Uint8",Uint8Array),ai(s(this._staging).get_Address(),t,1,"Uint8",Uint8Array)),this._staging}Dispose(){let e=this._framebuffer;(e??null)===null||e.Dispose(),this._framebuffer=null;let t=this._staging;(t??null)===null||t.Dispose(),this._staging=null}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EIFramebufferSurface$Lock(){return this.Lock()}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EIFramebufferSurface$LockForUpdate(e){return Oa.prototype.$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EIFramebufferSurface$LockForUpdate.call(this,e)}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Kr=class n{constructor(e,t){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked","[AwAUI.Graphics]AwAUI.Graphics.ILockedFramebuffer","System.IDisposable","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindow/BrowserSurface/Locked"),this._bitmap=e,this._owner=t}_bitmap=null;_disposed=!1;_owner=null;get_Address(){return s(this._bitmap).get_Address()}get_Size(){return d(s(this._bitmap).get_Size())}get_RowBytes(){return s(this._bitmap).get_RowBytes()}get_Format(){return s(this._bitmap).get_Format()}Dispose(){if(!this._disposed){this._disposed=!0;let e=this._owner,t=this._bitmap;s(e).Present(t)}}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EILockedFramebuffer$get_Address(){return this.get_Address()}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EILockedFramebuffer$get_Format(){return this.get_Format()}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EILockedFramebuffer$get_RowBytes(){return this.get_RowBytes()}$i$AwAUI_2EGraphics_AwAUI_2EGraphics_2EILockedFramebuffer$get_Size(){return this.get_Size()}$i$System_2EPrivate_2ECoreLib_System_2EIDisposable$Dispose(){return this.Dispose()}},Cs=(n,...e)=>n.$lambda$_2Ector$20_0(...e),xs=(n,...e)=>n.RequestFrame(...e);function Zl(n,e){return K(n,e,()=>n[e],t=>{n[e]=t})}A(new URL("./AwAUI/Browser/BrowserWindow.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow",Qn.prototype,null,["$backing$PresentCount"],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface",Vr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindow/BrowserSurface/Locked",Kr.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserWindow::<.ctor>b__20_0|32/0/1/void<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>|","System.Action<[AwAUI.Platform]AwAUI.Platform.ITextInputClient>",Cs],["[AwAUI.Platform]AwAUI.Platform.WindowImpl::RequestFrame|32/0/0/void|","System.Action",xs]],[],["../Graphics/Backends.js","../Graphics/Bitmap.js","../Pixels.js","../Platform/DragDrop.js","../Platform/GestureInput.js","../Platform/Input.js","../Platform/TextInput.js","../Platform/WindowImpl.js","../Platform/WindowLifecycle.js","../Point.js","./Accessibility/BrowserAccessibilityBridge.js","./BrowserDragCodec.js","./BrowserNativeViewHost.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindowChromeLogic.js","./CanvasMetrics.js","./DomKeyMap.js","./DomProtocol.js","./FrameBytes.js","./FrameScheduler.js","./PointerTranslator.js","./PresentHelpers.js","./TextComposition.js","./TextInputHintsMapping.js"],null);function Es(n){return R(j(Float64Array),n,"System.Double",null)}var ht=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.AttachAlreadyAttached")}static $copy(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},_t=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.AttachNoContext","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.AttachNoContext")}static $copy(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},Ke=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.AttachNotFound","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.AttachNotFound")}static $copy(e,t){return t??=new n,t}$fieldsEqual(e){return!0}},hn=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.AttachResult","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.AttachResult")}static ErrorAlreadyAttached=0;static ErrorNoContext=0;static Fields=0;static TagAlreadyAttached=0;static TagNoContext=0;static TagNotFound=0;static TagOk=0;_canvas=new we;_tag=0;static $copy(e,t){return t??=new n,t._canvas=d(e._canvas,t._canvas),t._tag=e._tag,t}$fieldsEqual(e){return!(!$(this._tag,e._tag,"System.Byte")||!$(this._canvas,e._canvas,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas"))}$hashCode(){return Z(this._tag,"System.Byte")}static $new$8d046ed457ef8f98(e){let t=new n;return t.$ctor$8d046ed457ef8f98(e),t}$ctor$8d046ed457ef8f98(e){this._tag=3,this._canvas=d(e,this._canvas)}static $new$2feb69a3db5a3bf8(e){let t=new n;return t.$ctor$2feb69a3db5a3bf8(e),t}$ctor$2feb69a3db5a3bf8(e){this._tag=0,d(new we,this._canvas)}static $new$f14316f1463adbce(e){let t=new n;return t.$ctor$f14316f1463adbce(e),t}$ctor$f14316f1463adbce(e){this._tag=1,d(new we,this._canvas)}static $new$2e57be14d7f76cf5(e){let t=new n;return t.$ctor$2e57be14d7f76cf5(e),t}$ctor$2e57be14d7f76cf5(e){this._tag=2,d(new we,this._canvas)}TryGetValue$a5488bb4ea7c06b8(e){return(this._tag|0)===3?(e.set(this._canvas),1):(e.set(new we),0)}TryGetValue$d193c50379766efb(e){return e.set(new Ke),(this._tag|0)===0?1:0}TryGetValue$e199ebc9c88429b3(e){return e.set(new ht),(this._tag|0)===1?1:0}TryGetValue$049e52a3e111782d(e){return e.set(new _t),(this._tag|0)===2?1:0}static Parse(e,t){let r=new Ke;if((e??null)===null||!e.length)return r=new Ke,n.$new$2feb69a3db5a3bf8(d(r));if(e.length<7)return I(e,0,!1)!==-1?I(e,0,!1)!==-2?(r=new Ke,n.$new$2feb69a3db5a3bf8(d(r))):n.$new$2e57be14d7f76cf5(new _t):n.$new$f14316f1463adbce(new ht);let i=I(e,5,!1)!==1?I(e,5,!1)!==0&t:1,a=I(e,6,!1)!==0?1:0;return n.$new$8d046ed457ef8f98(we.$new(I(e,0,!1),I(e,1,!1),I(e,2,!1),I(e,3,!1),I(e,4,!1),i,a))}},we=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.AttachedCanvas>","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.AttachedCanvas")}$backing$Alpha=!1;$backing$CssHeight=0;$backing$CssWidth=0;$backing$DeviceHeight=0;$backing$DevicePixelRatio=0;$backing$DeviceWidth=0;$backing$Visible=!1;static $copy(e,t){return t??=new n,t.$backing$Alpha=e.$backing$Alpha,t.$backing$CssHeight=e.$backing$CssHeight,t.$backing$CssWidth=e.$backing$CssWidth,t.$backing$DeviceHeight=e.$backing$DeviceHeight,t.$backing$DevicePixelRatio=e.$backing$DevicePixelRatio,t.$backing$DeviceWidth=e.$backing$DeviceWidth,t.$backing$Visible=e.$backing$Visible,t}static $new(e,t,r,i,a,o,l){let c=new n;return c.$ctor(e,t,r,i,a,o,l),c}$ctor(e,t,r,i,a,o,l){this.$backing$CssWidth=e,this.$backing$CssHeight=t,this.$backing$DevicePixelRatio=r,this.$backing$DeviceWidth=i,this.$backing$DeviceHeight=a,this.$backing$Alpha=!!o,this.$backing$Visible=!!l}get_CssWidth(){return this.$backing$CssWidth}get_CssHeight(){return this.$backing$CssHeight}get_DevicePixelRatio(){return this.$backing$DevicePixelRatio}get_DeviceWidth(){return this.$backing$DeviceWidth}get_DeviceHeight(){return this.$backing$DeviceHeight}get_Alpha(){return this.$backing$Alpha}get_Visible(){return this.$backing$Visible}get_Metrics(){return d(Le.Compute(this.get_CssWidth(),this.get_CssHeight(),this.get_DevicePixelRatio(),this.get_DeviceWidth(),this.get_DeviceHeight()))}ToString(){let e=ma();return v(e,"AttachedCanvas"),v(e," { "),this.PrintMembers(e)&&N(e,32),N(e,125),st(e)}PrintMembers(e){v(e,"CssWidth = "),v(e,Xt(this.get_CssWidth(),"System.Double")),v(e,", CssHeight = "),v(e,Xt(this.get_CssHeight(),"System.Double")),v(e,", DevicePixelRatio = "),v(e,Xt(this.get_DevicePixelRatio(),"System.Double")),v(e,", DeviceWidth = "),v(e,Xt(this.get_DeviceWidth(),"System.Double")),v(e,", DeviceHeight = "),v(e,Xt(this.get_DeviceHeight(),"System.Double")),v(e,", Alpha = "),v(e,this.get_Alpha()?"True":"False"),v(e,", Visible = "),v(e,this.get_Visible()?"True":"False"),v(e,", Metrics = ");let t=d(this.get_Metrics());return v(e,t.ToString()),1}GetHashCode(){return Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(Math.imul(at(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$CssWidth,"System.Double"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$CssHeight,"System.Double"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DevicePixelRatio,"System.Double"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DeviceWidth,"System.Double"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DeviceHeight,"System.Double"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.$backing$Alpha,"System.Boolean"),-1521134295)+at(ae("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.$backing$Visible,"System.Boolean")|0}Equals(e){return _(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas")===null?0:this.Equals$55bbb125(J(e,"[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",!0))}Equals$55bbb125(e){let t,r,i,a,o;return Oe(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$CssWidth,e.$backing$CssWidth,"System.Double")&&Oe(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$CssHeight,e.$backing$CssHeight,"System.Double")&&Oe(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DevicePixelRatio,e.$backing$DevicePixelRatio,"System.Double")&&Oe(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DeviceWidth,e.$backing$DeviceWidth,"System.Double")&&Oe(ae("System.Collections.Generic.EqualityComparer<System.Double>","System.Double"),this.$backing$DeviceHeight,e.$backing$DeviceHeight,"System.Double")&&(o=ae("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),a=this.$backing$Alpha,i=e.$backing$Alpha,r=!!a,t=!!i,Oe(o,r,t,"System.Boolean"))?Oe(ae("System.Collections.Generic.EqualityComparer<System.Boolean>","System.Boolean"),!!this.$backing$Visible,!!e.$backing$Visible,"System.Boolean"):0}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$objectString(){return this.ToString()}$v$System_2EPrivate_2ECoreLib_System_2EObject$Equals(e){return this.Equals(e)}$v$System_2EPrivate_2ECoreLib_System_2EObject$GetHashCode(){return this.GetHashCode()}};A(new URL("./AwAUI/Browser/AttachResult.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.AttachAlreadyAttached",ht.prototype,ht.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNoContext",_t.prototype,_t.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachNotFound",Ke.prototype,Ke.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachResult",hn.prototype,hn.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.AttachedCanvas",we.prototype,we.$copy,[],!1]],[],[],["./CanvasMetrics.js"],null);var Zn=class{$ctor(){}};var Jn=class n extends Zn{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher","[AwAUI.Platform]AwAUI.Platform.Launcher","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserLauncher"),Zn.prototype.$ctor.call(this)}};A(new URL("./AwAUI/Browser/BrowserLauncher.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLauncher",Jn.prototype,null,[],!1]],[],[],["../Platform/Launcher.js"],null);var er=class{$ctor(){}};var tr=class n extends er{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService","[AwAUI.Platform]AwAUI.Platform.LocationHistoryService","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserLocationHistoryService"),er.prototype.$ctor.call(this)}LocationChanged=null;_initialized=!1;EnsureInitialized(){this._initialized||(this._initialized=!0,ds())}HandleExternalLocationChanged(e){let t=this.LocationChanged;(t??null)!==null&&t(e||"/")}};A(new URL("./AwAUI/Browser/BrowserLocationHistoryService.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserLocationHistoryService",tr.prototype,null,[],!1]],[],[],["../Platform/LocationHistoryService.js"],null);var nr=class{Activated=null;Dismissed=null;$ctor(){}OnActivated(e){(0,this.Activated)?.(e)}OnDismissed(e){(0,this.Dismissed)?.(e)}},rr=class n{constructor(e,t,r){y(this,["[AwAUI.Platform]AwAUI.Platform.NotificationActivatedEventArgs","System.Object"],n.prototype,null,"AwAUI.Platform.NotificationActivatedEventArgs"),this.$backing$NotificationId=e??"",this.$backing$ActionId=t,this.$backing$Payload=r}$backing$ActionId=null;$backing$NotificationId=null;$backing$Payload=null},ir=class n{constructor(e,t){y(this,["[AwAUI.Platform]AwAUI.Platform.NotificationDismissedEventArgs","System.Object"],n.prototype,null,"AwAUI.Platform.NotificationDismissedEventArgs"),this.$backing$NotificationId=e??"",this.$backing$Reason=t}$backing$NotificationId=null;$backing$Reason=0};A(new URL("./AwAUI/Platform/Notifications.js",import.meta.url).href,[["[AwAUI.Platform]AwAUI.Platform.NotificationActivatedEventArgs",rr.prototype,null,[],!1],["[AwAUI.Platform]AwAUI.Platform.NotificationDismissedEventArgs",ir.prototype,null,[],!1]],[],[],[],null);var ar=class n extends nr{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService","[AwAUI.Platform]AwAUI.Platform.NotificationService","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserNotificationService"),this._payloads=ze(ne("System.StringComparer"),"System.Collections.Generic.Dictionary<System.String, System.String>","System.Collections.Generic.KeyValuePair<System.String, System.String>","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$Equals","$i$System_2EPrivate_2ECoreLib_System_2ECollections_2EGeneric_2EIEqualityComparer_601__string$GetHashCode"),nr.prototype.$ctor.call(this)}_nextId=0;_payloads=null;HandleActivated(e){let t;se(this._payloads,e,b(()=>t,r=>{t=r}),null,"System.String"),this.OnActivated(new rr(e,null,t))}HandleClosed(e){en(this._payloads,e,"System.String"),this.OnDismissed(new ir(e,1))}};A(new URL("./AwAUI/Browser/BrowserNotifications.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserNotificationService",ar.prototype,null,[],!1]],[],[],["../Platform/Notifications.js"],null);var or=class{Changed=null;get_AccentColor(){return d(null)}get_HighContrast(){return 0}get_DoubleClickTime(){return d(Qe.FromMilliseconds$0f12a9b9213ca52b(500n))}get_DoubleClickDistance(){return 4}get_TouchDoubleClickDistance(){return 16}get_PrimaryPointerCapability(){return 2}get_AnyPointerCapability(){return 2}get_FontScale(){return 1}add_Changed(e){let t,r=this.Changed;do{t=r;let i=le(At(t,e),"System.Action");r=Te(V(this,"Changed",Us),i,t)}while(r!==t)}remove_Changed(e){let t,r=this.Changed;do{t=r;let i=le(wt(t,e),"System.Action");r=Te(V(this,"Changed",Us),i,t)}while(r!==t)}OnChanged(){(0,this.Changed)?.()}$ctor(){}};function Us(n,e){return K(n,e,()=>n[e],t=>{n[e]=t})}var yt=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot","System.IEquatable<[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot>","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.BrowserPlatformSettingsSnapshot")}$backing$AccentColor=null;$backing$AnyPointerCoarse=!1;$backing$HighContrast=!1;$backing$PrimaryPointerCoarse=!1;static $copy(e,t){return t??=new n,t.$backing$AccentColor=d(e.$backing$AccentColor,t.$backing$AccentColor),t.$backing$AnyPointerCoarse=e.$backing$AnyPointerCoarse,t.$backing$HighContrast=e.$backing$HighContrast,t.$backing$PrimaryPointerCoarse=e.$backing$PrimaryPointerCoarse,t}static $new(e,t,r,i){let a=new n;return a.$ctor(e,t,r,i),a}$ctor(e,t,r,i){this.$backing$HighContrast=!!e,this.$backing$AccentColor=d(t,this.$backing$AccentColor),this.$backing$PrimaryPointerCoarse=!!r,this.$backing$AnyPointerCoarse=!!i}get_HighContrast(){return this.$backing$HighContrast}get_AccentColor(){return d(this.$backing$AccentColor)}get_PrimaryPointerCoarse(){return this.$backing$PrimaryPointerCoarse}get_AnyPointerCoarse(){return this.$backing$AnyPointerCoarse}Equals$e283d956(e){return(this.get_HighContrast()|0)===(e.get_HighContrast()|0)&&gr(d(this.get_AccentColor()),d(e.get_AccentColor()),"[AwAUI.Foundation]AwAUI.Color")&&(this.get_PrimaryPointerCoarse()|0)===(e.get_PrimaryPointerCoarse()|0)&&(this.get_AnyPointerCoarse()|0)===(e.get_AnyPointerCoarse()|0)?1:0}Equals(e){let t=new n,r=_(e,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot");return r!==null&&(t=J(r,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",!0),1)?this.Equals$e283d956(d(t)):0}GetHashCode(){return pt.Combine$b816d2527708b052(this.get_HighContrast()?1:0,Z(d(this.get_AccentColor()),"[AwAUI.Foundation]AwAUI.Color"))}$hashCode(){return this.GetHashCode()}$objectEquals(e){return this.Equals(e)}$v$System_2EPrivate_2ECoreLib_System_2EObject$Equals(e){return this.Equals(e)}$v$System_2EPrivate_2ECoreLib_System_2EObject$GetHashCode(){return this.GetHashCode()}},_n=class n{static ParsePreferenceFlags(e){return(e??null)===null||e.length<2?R(null,2,"System.Boolean",null):R(null,2,"System.Boolean",[I(e,0,!1)!==0,I(e,1,!1)!==0])}static ParseSettings(e){let t=new We;if(!e)return new yt;let r=ke(e,124,0),i=s(r).length?I(r,0,!1)==="1":0,a=null;s(r).length>=3&&I(r,1,!1)==="1"&&n.TryParseCssColor(I(r,2,!1),b(()=>t,c=>{t=d(c,t)}))&&(a=d(d(t)));let o=s(r).length>3?I(r,3,!1)==="1":0,l=s(r).length>4?I(r,4,!1)==="1":0;return yt.$new(i,d(a),o,l)}static TryParseCssColor(e,t){if(t.set(new We),Zt(e))return 0;let r=ct(e);return s(r).length?r.charCodeAt(0)===35?We.TryParse$dac17416c0692066(r,t):n.StartsWithFunction(r,"rgb")||n.StartsWithFunction(r,"rgba")?n.TryParseRgb(r,t):n.StartsWithFunction(r,"color")?n.TryParseColorSrgb(r,t):0:0}static StartsWithFunction(e,t){return s(e).length>s(t).length&&Pa(e,t,5)&&(Ce(e,t.length)|0)===40?1:0}static TryParseRgb(e,t){let r,i,a;t.set(new We);let o=Qt(e,40),l=si(e,41);if((o|0)<0||(l|0)<=(o|0))return 0;let c=li(xa(Ee(e,o+1|0,l-o-1|0),47,32),R(j(Uint16Array),3,"System.Char",[44,32,9]),1);return s(c).length<3||!n.TryParseByte(I(c,0,!1),255,b(()=>r,f=>{r=f|0}))||!n.TryParseByte(I(c,1,!1),255,b(()=>i,f=>{i=f|0}))||!n.TryParseByte(I(c,2,!1),255,b(()=>a,f=>{a=f|0}))?0:(t.set(We.FromRgb(r,i,a)),1)}static TryParseColorSrgb(e,t){let r,i,a;t.set(new We);let o=Qt(e,40),l=si(e,41);if((o|0)<0||(l|0)<=(o|0))return 0;let c=ct(Ee(e,o+1|0,l-o-1|0)),f=Qt(c,32);if((f|0)<0||!Ea(Ee(c,0,f),"srgb",5))return 0;let u=li(vr(c,f+1|0),R(j(Uint16Array),2,"System.Char",[32,9]),1);return s(u).length<3||!n.TryParseUnit(I(u,0,!1),b(()=>r,m=>{r=globalThis.Math.fround(m)}))||!n.TryParseUnit(I(u,1,!1),b(()=>i,m=>{i=globalThis.Math.fround(m)}))||!n.TryParseUnit(I(u,2,!1),b(()=>a,m=>{a=globalThis.Math.fround(m)}))?0:(t.set(We.$new(r,i,a,1)),1)}static TryParseByte(e,t,r){let i,a,o;if(r.set(0),e=ct(e),oi(e,"%",4)){if(!Lt(Ee(e,0,s(e).length-1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),b(()=>a,l=>{a=l})))return 0;i=a*t/100}else if(!Lt(e,167,te("System.Globalization.CultureInfo|System.IFormatProvider"),b(()=>i,l=>{i=l})))return 0;return Number.isNaN(i)||(o=i,globalThis.Math.abs(o)===1/0)?0:(r.set(globalThis.Math.min(globalThis.Math.max(W.Round$f90e3e42924eccbf(W.Max$7b170c519a44d1bf(0,W.Min$2b8d95d2fa456cb4(t,i))),0),255)|0),1)}static TryParseUnit(e,t){let r,i,a;return t.set(globalThis.Math.fround(0)),oi(e,"%",4)?Lt(Ee(e,0,s(e).length-1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),b(()=>i,o=>{i=o}))?(t.set(globalThis.Math.fround(W.Max$7b170c519a44d1bf(0,W.Min$2b8d95d2fa456cb4(100,i))/100)),1):0:!Lt(e,167,te("System.Globalization.CultureInfo|System.IFormatProvider"),b(()=>r,o=>{r=o}))||Number.isNaN(r)||(a=r,globalThis.Math.abs(a)===1/0)?0:(t.set(globalThis.Math.fround(W.Max$7b170c519a44d1bf(0,W.Min$2b8d95d2fa456cb4(1,r)))),1)}};A(new URL("./AwAUI/Browser/BrowserPreferenceCodec.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettingsSnapshot",yt.prototype,yt.$copy,[],!1]],[],[],["../Color.js","../HashCodeCompat.js"],null);var sr=class n extends or{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings","[AwAUI.Platform]AwAUI.Platform.PlatformSettings","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPlatformSettings",["_accentColor"]),or.prototype.$ctor.call(this)}_accentColor=null;_anyPointerCoarse=!1;_highContrast=!1;_initialized=!1;_primaryPointerCoarse=!1;get_HighContrast(){return this._highContrast}get_AccentColor(){return d(this._accentColor)}get_PrimaryPointerCapability(){return this._primaryPointerCoarse?1:2}get_AnyPointerCapability(){return this._anyPointerCoarse?1:2}Initialize(){if(!this._initialized){this._initialized=!0;{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(d(_n.ParseSettings(Xo())))}finally{B(e)}}catch(t){if(L(e,t)===0)this.Apply(new yt);else throw t}}}}Refresh(){if(this._initialized){let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{this.Apply(d(_n.ParseSettings(Yo())))}finally{B(e)}}catch(t){if(L(e,t)!==0)throw t}}}Apply(e){let t=(e.get_HighContrast()|0)!==(this._highContrast|0)||!gr(d(e.get_AccentColor()),d(this._accentColor),"[AwAUI.Foundation]AwAUI.Color")||(e.get_PrimaryPointerCoarse()|0)!==(this._primaryPointerCoarse|0)||(e.get_AnyPointerCoarse()|0)!==(this._anyPointerCoarse|0)?1:0,r=e.get_HighContrast();this._highContrast=!!r;let i=d(e.get_AccentColor());this._accentColor=d(i,this._accentColor);let a=e.get_PrimaryPointerCoarse();this._primaryPointerCoarse=!!a;let o=e.get_AnyPointerCoarse();this._anyPointerCoarse=!!o,t&&this.OnChanged()}},lr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences","[AwAUI.Platform]AwAUI.Platform.IAppearancePreference","[AwAUI.Platform]AwAUI.Platform.IReducedMotionPreference","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPreferences")}PrefersDarkChanged=null;PrefersReducedMotionChanged=null;_initialized=!1;_prefersDark=!1;_prefersReducedMotion=!1;get_PrefersDark(){return this._prefersDark}get_PrefersReducedMotion(){return this._prefersReducedMotion}add_PrefersDarkChanged(e){let t,r=this.PrefersDarkChanged;do{t=r;let i=le(At(t,e),"System.Action<System.Boolean>");r=Te(V(this,"PrefersDarkChanged",Yr),i,t)}while(r!==t)}remove_PrefersDarkChanged(e){let t,r=this.PrefersDarkChanged;do{t=r;let i=le(wt(t,e),"System.Action<System.Boolean>");r=Te(V(this,"PrefersDarkChanged",Yr),i,t)}while(r!==t)}add_PrefersReducedMotionChanged(e){let t,r=this.PrefersReducedMotionChanged;do{t=r;let i=le(At(t,e),"System.Action<System.Boolean>");r=Te(V(this,"PrefersReducedMotionChanged",Yr),i,t)}while(r!==t)}remove_PrefersReducedMotionChanged(e){let t,r=this.PrefersReducedMotionChanged;do{t=r;let i=le(wt(t,e),"System.Action<System.Boolean>");r=Te(V(this,"PrefersReducedMotionChanged",Yr),i,t)}while(r!==t)}Initialize(){if(!this._initialized){this._initialized=!0;{let e=k(t=>{try{if((()=>{let r=_(t,"System.Exception");return r!==null&&_(r,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{let t=_n.ParsePreferenceFlags(Dt((a=>Array.isArray(a)?Float64Array.from(a):a)(Vo()),"System.Double[]",Jl)),r=I(t,0,!1)&255;this._prefersDark=!!r;let i=I(t,1,!1)&255;this._prefersReducedMotion=!!i}finally{B(e)}}catch(t){if(L(e,t)===0)this._prefersDark=!1,this._prefersReducedMotion=!1;else throw t}}}}HandleChange(e,t){switch(e|0){case 0:if((this._prefersDark|0)!==(t|0)){this._prefersDark=!!t;let r=this.PrefersDarkChanged;(r??null)===null||r(!!t)}break;case 1:if((this._prefersReducedMotion|0)!==(t|0)){this._prefersReducedMotion=!!t;let r=this.PrefersReducedMotionChanged;(r??null)===null||r(!!t)}}}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIAppearancePreference$add_PrefersDarkChanged(e){return this.add_PrefersDarkChanged(e)}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIAppearancePreference$get_PrefersDark(){return this.get_PrefersDark()}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIAppearancePreference$remove_PrefersDarkChanged(e){return this.remove_PrefersDarkChanged(e)}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIReducedMotionPreference$add_PrefersReducedMotionChanged(e){return this.add_PrefersReducedMotionChanged(e)}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIReducedMotionPreference$get_PrefersReducedMotion(){return this.get_PrefersReducedMotion()}$i$AwAUI_2EPlatform_AwAUI_2EPlatform_2EIReducedMotionPreference$remove_PrefersReducedMotionChanged(e){return this.remove_PrefersReducedMotionChanged(e)}};function Yr(n,e){return K(n,e,()=>n[e],t=>{n[e]=t})}A(new URL("./AwAUI/Browser/BrowserPreferences.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatformSettings",sr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPreferences",lr.prototype,null,[],!1]],[],[],["../Platform/PlatformSettings.js","./BrowserPreferenceCodec.js"],null);function Jl(n){return R(j(Float64Array),n,"System.Double",null)}var cr=class{Changed=null;OnChanged(){(0,s(this).Changed)?.()}$ctor(){}},yn=class n{constructor(e,t,r,i,a){y(this,["[AwAUI.Platform]AwAUI.Platform.Screen","System.Object"],n.prototype,null,"AwAUI.Platform.Screen",["$backing$Bounds","$backing$WorkingArea"]),this.$backing$Name=e??"";let o=d(t);this.$backing$Bounds=d(o,this.$backing$Bounds);let l=d(r);this.$backing$WorkingArea=d(l,this.$backing$WorkingArea);let c=i>0&&Math.abs(i)!==1/0?i:1;this.$backing$Scaling=c,this.$backing$IsPrimary=!!a}$backing$Bounds=new $e;$backing$IsPrimary=!1;$backing$Name=null;$backing$Scaling=0;$backing$WorkingArea=new $e;get_Name(){return this.$backing$Name}get_Bounds(){return d(this.$backing$Bounds)}get_WorkingArea(){return d(this.$backing$WorkingArea)}get_Scaling(){return this.$backing$Scaling}get_IsPrimary(){return this.$backing$IsPrimary}ToString(){let e=jt(4,4),t=this.get_Name();ve(e,t),Se(e," ");let r=xe("[AwAUI.Foundation]AwAUI.Rect",this.get_Bounds(),!0);ve(e,r),Se(e," @");let i=xe("System.Double",this.get_Scaling(),!0);return ve(e,i),Se(e,"x"),ve(e,this.get_IsPrimary()?" (primary)":""),Vt(e)}$objectString(){return this.ToString()}};A(new URL("./AwAUI/Platform/Screens.js",import.meta.url).href,[["[AwAUI.Platform]AwAUI.Platform.Screen",yn.prototype,null,[],!1]],[],[],["../Rect.js"],null);var ur=class n extends cr{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserScreens","[AwAUI.Platform]AwAUI.Platform.Screens","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserScreens"),cr.prototype.$ctor.call(this);{let r=k(i=>{try{if((()=>{let a=_(i,"System.Exception");return a!==null&&_(a,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{jo()}finally{B(r)}}catch(i){if(L(r,i)!==0)throw i}}let e=n.ReadScreen(),t=R(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);this._all=t,this._primary=e}_all=null;_primary=null;Refresh(){let e=n.ReadScreen();if(!(s(s(this)._all).length===1&&n.Same(this._primary,e))){let t=R(null,1,"[AwAUI.Platform]AwAUI.Platform.Screen",[e]);s(this)._all=t,this._primary=e,this.OnChanged()}}static Same(e,t){return(s(e).get_Name()??null)===(s(t).get_Name()??null)&&$e.op_Equality(d(e.get_Bounds()),d(t.get_Bounds()))&&$e.op_Equality(d(e.get_WorkingArea()),d(t.get_WorkingArea()))&&e.get_Scaling()===t.get_Scaling()&&(e.get_IsPrimary()|0)===(t.get_IsPrimary()|0)?1:0}static ReadScreen(){let e;{let r=k(i=>{try{if((()=>{let a=_(i,"System.Exception");return a!==null&&_(a,"System.OutOfMemoryException")===null?1:0})())return 0}catch{}return-1});try{try{e=qo()??""}finally{B(r)}}catch(i){if(L(r,i)===0)e="";else throw i}}let t=ke(e,124,0);if(s(t).length>=8){let r=new Float64Array(7),i=1;for(let a=0;a<r.length;a++)if(!Lt(I(t,a+1|0,!1),167,te("System.Globalization.CultureInfo|System.IFormatProvider"),La(r,a,!1))){i=0;break}if(i){let a=r[0],o=r[1],l=r[2],c=r[3],f=r[4],u=r[5],m=r[6];if(a>0&&o>0&&l>0&&c>0)return new yn(I(t,0,!1)?I(t,0,!1):"Browser",$e.$new$3827ecebbb7d024c(0,0,Math.fround(a),Math.fround(o)),$e.$new$3827ecebbb7d024c(Math.fround(f),Math.fround(u),Math.fround(l),Math.fround(c)),m,1)}}return new yn("Browser",d($e.get_Empty()),d($e.get_Empty()),1,1)}};A(new URL("./AwAUI/Browser/BrowserScreens.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.BrowserScreens",ur.prototype,null,[],!1]],[],[],["../Platform/Screens.js","../Rect.js"],null);var fr=class n{constructor(e){y(this,["[AwAUI.Browser]AwAUI.Browser.DispatchQueue","System.Object"],n.prototype,null,"AwAUI.Browser.DispatchQueue"),this._queue=ja("System.Collections.Generic.Queue<System.Action>",null),this._requestDrain=e??(()=>{throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"requestDrain")})()}_queue=null;_requestDrain=null;_scheduled=!1;Enqueue(e){let t;if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"action");let r=this._queue;De(r);{let i=null;try{qa(this._queue,e),t=(this._scheduled|0)===0?1:0,this._scheduled=!0}catch(a){throw i=H(a),a}finally{Ge(r),i!==null&&q(i)}}t&&s(this._requestDrain)()}Drain(){let e,t,r,i=this._queue;De(i);{let a=null;try{e=xr(this._queue),this._scheduled=!1}catch(o){throw a=H(o),o}finally{Ge(i),a!==null&&q(a)}}{let a=null;try{for(let o=0;o<(e|0);o++){let l=this._queue;De(l);{let c=null;try{if(!xr(this._queue))break;t=Va(this._queue)}catch(f){throw c=H(f),f}finally{Ge(l),c!==null&&q(c)}}s(t)()}}catch(o){throw a=H(o),o}finally{{let o=this._queue;De(o);{let l=null;try{r=(xr(this._queue)|0)>0&&(this._scheduled|0)===0?1:0,r&&(this._scheduled=!0)}catch(c){throw l=H(c),c}finally{Ge(o),l!==null&&q(l)}}r&&s(this._requestDrain)()}a!==null&&q(a)}}}};A(new URL("./AwAUI/Browser/DispatchQueue.js",import.meta.url).href,[["[AwAUI.Browser]AwAUI.Browser.DispatchQueue",fr.prototype,null,[],!1]],[],[],[],null);var Xr=class n{constructor(){y(this,["[AwAUI.Browser]<PrivateImplementationDetails>","System.Object"],n.prototype,null,"<PrivateImplementationDetails>")}static ThrowSwitchExpressionException(e){throw s(Ra(e))}},Qr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher","[AwAUI.Foundation]AwAUI.Threading.IDispatcher","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserDispatcher"),this._threadId=ei()|0,this._mainContext=Xi(),this._queue=new fr(Ht(this,Ps,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",1,0))}_mainContext=null;_queue=null;_threadId=0;CheckAccess(){return(ei()|0)===(this._threadId|0)?1:0}Post(e){s(this._queue).Enqueue(e)}Drain(){s(this._queue).Drain()}RequestDrain(){if(this.CheckAccess())Di();else if((this._mainContext??null)!==null){let e=this._mainContext,t=dr.$callback7_0??=Ht(dr.$singleton,Rs,"[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",2,1,null,!0);typeof s(e).$v$System_2EPrivate_2ECoreLib_System_2EThreading_2ESynchronizationContext$Post=="function"?e.$v$System_2EPrivate_2ECoreLib_System_2EThreading_2ESynchronizationContext$Post(t,null):Qi(e,t,null)}}$i$AwAUI_2EFoundation_AwAUI_2EThreading_2EIDispatcher$CheckAccess(){return this.CheckAccess()}$i$AwAUI_2EFoundation_AwAUI_2EThreading_2EIDispatcher$Post(e){return this.Post(e)}},dr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserDispatcher/<>c")}static $callback7_0=null;static $singleton=null;static{n.$singleton=new n}$lambda$RequestDrain$7_0(e){Di()}},$t=class n extends ui{constructor(){super(),y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform","[AwAUI.Platform]AwAUI.Platform.PlatformBackend","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserPlatform"),this._dispatcher=new Qr,this._windows=Jt("System.Collections.Generic.Dictionary<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>","System.Collections.Generic.KeyValuePair<System.Int32, [AwAUI.Browser]AwAUI.Browser.BrowserWindow>"),this._exit=_a(64,"System.Threading.Tasks.TaskCompletionSource<System.Boolean>","System.Boolean"),this._clipboard=new jn,this._nextHandle=1,ui.prototype.$ctor.call(this)}static s_current=null;_clipboard=null;_dialogs=null;_dispatcher=null;_exit=null;_launcher=null;_locationHistory=null;_nextHandle=0;_notifications=null;_preferences=null;_screens=null;_settings=null;_share=null;_storage=null;_windows=null;static get_Current(){return n.s_current}static CreateAsync(e){let t=new mr;return t.$builder=It(),t.$state=-1,Tt(V(b(()=>t,r=>{t=d(r,t)}),"$builder",r=>K(r,"$builder",()=>r.get().$builder,i=>{r.get().$builder=i}),!0),t,r=>r.MoveNext()),kt(Et(t.$builder),"System.Threading.Tasks.Task<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")}get_Dispatcher(){return this._dispatcher}AttachCanvas(e,t){let r=new we,i=new we,a=new Ke,o=new ht,l=new _t;if((e??null)===null)throw E(["System.ArgumentNullException","System.ArgumentException","System.SystemException","System.Exception","System.Object"],"Value cannot be null.",null,"canvasId");Ma.VerifyAccess(this._dispatcher),(t??null)===null&&(t=new Zr);let c=this._nextHandle;this._nextHandle=c+1|0;let f=s(t).get_PreventContextMenu()|(s(t).get_UseCoalescedEvents()?2:0)|(s(t).get_PauseWhenOffscreen()?4:0)|(s(t).get_WebGL()?8:0),u=s(t).get_Transparent(),m=d(hn.Parse(Dt((h=>Array.isArray(h)?Float64Array.from(h):h)(Do(c,e,!!u,f)),"System.Double[]",ec),s(t).get_Transparent()));if(m.TryGetValue$a5488bb4ea7c06b8(b(()=>i,h=>{i=d(h,i)})))r=d(i);else{if(m.TryGetValue$d193c50379766efb(b(()=>a,h=>{a=d(h,a)}))){let h="No <canvas> element with id '"+(e??"")+"'.";throw E(["System.ArgumentException","System.SystemException","System.Exception","System.Object"],h??"Value does not fall within the expected range.",null,"canvasId")}if(m.TryGetValue$e199ebc9c88429b3(b(()=>o,h=>{o=d(h,o)}))){let h="The <canvas> '"+(e??"")+"' is already attached to a window.";throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],h??"Operation is not valid due to the current state of the object.",null,null)}if(m.TryGetValue$049e52a3e111782d(b(()=>l,h=>{l=d(h,l)}))){let h="Cannot get a 2D context for <canvas> '"+(e??"")+"' (it already has another context type).";throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],h??"Operation is not valid due to the current state of the object.",null,null)}Xr.ThrowSwitchExpressionException(xe("[AwAUI.Browser]AwAUI.Browser.AttachResult",m,!0))}let g=d(r),p=new Qn(this,c,e,t,b(()=>g,h=>{g=d(h,g)}));return Je(this._windows,c,p,"System.Int32"),p}Exit(){ya(this._exit,!0)}get_Notifications(){return this.get_NotificationsService()}get_NotificationsService(){let e=s(this)._notifications;if((e??null)===null){let t=new ar;s(this)._notifications=t,e=t}return e}get_LocationHistoryServiceInstance(){if((s(this)._locationHistory??null)===null){let e=new tr;e.EnsureInitialized(),s(this)._locationHistory=e}return s(this)._locationHistory}GetService(){let e=_(this,"[AwAUI.Platform]AwAUI.Platform.PlatformSettings");return e!==null?e:J(_(n.prototype.get_Clipboard.call(this),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??J(_(this.get_Screens(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??J(_(this.get_StorageProvider(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??J(_(this.get_Launcher(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??J(_(this.get_Notifications(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)??J(_(this.get_BrowserSettings(),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings"),"[AwAUI.Platform]AwAUI.Platform.PlatformSettings",!1)}get_Preferences(){if((s(this)._preferences??null)===null){let e=new lr;e.Initialize(),s(this)._preferences=e}return s(this)._preferences}get_BrowserSettings(){if((s(this)._settings??null)===null){let e=new sr;e.Initialize(),s(this)._settings=e}return s(this)._settings}get_Screens(){let e=this._screens;if((e??null)===null){let t=new ur;this._screens=t,e=t}return e}get_Launcher(){let e=this._launcher;if((e??null)===null){let t=new Jn;this._launcher=t,e=t}return e}get_StorageProvider(){let e=this._storage;if((e??null)===null){let t=new gt;this._storage=t,e=t}return e}get_Clipboard(){return this._clipboard}FindWindow(e){let t;return se(s(this)._windows,e,b(()=>t,r=>{t=r}),null,"System.Int32")?t:null}Remove(e){en(this._windows,s(e).get_Handle(),"System.Int32")}DrainDispatcher(){s(s(this)._dispatcher).Drain()}RefreshScreens(){s(this)._screens?.Refresh()}},mr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18","System.Runtime.CompilerServices.IAsyncStateMachine","System.ValueType","System.Object"],n.prototype,n.$copy,"AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18")}$awaiter1=null;$builder=null;$local$platform$2=null;$state=0;static $copy(e,t){return t??=new n,t.$awaiter1=e.$awaiter1,t.$builder=e.$builder,t.$local$platform$2=e.$local$platform$2,t.$state=e.$state,t}$fieldsEqual(e){return!(!$(this.$state,e.$state,"System.Int32")||!$(this.$builder,e.$builder,"System.Runtime.CompilerServices.AsyncTaskMethodBuilder<[AwAUI.Browser]AwAUI.Browser.BrowserPlatform>")||!$(this.$local$platform$2,e.$local$platform$2,"[AwAUI.Browser]AwAUI.Browser.BrowserPlatform")||!$(this.$awaiter1,e.$awaiter1,"System.Runtime.CompilerServices.ConfiguredTaskAwaitable/ConfiguredTaskAwaiter"))}$hashCode(){return Z(this.$state,"System.Int32")}MoveNext(){let e,t,r=this.$state;{let i=k(a=>1);try{try{if(r){if(($t.s_current??null)!==null)throw E(["System.InvalidOperationException","System.SystemException","System.Exception","System.Object"],"Only one BrowserPlatform may be created per runtime.",null,null);this.$local$platform$2=new $t,$t.s_current=this.$local$platform$2}{let a=k(o=>0);try{try{if(r){if(t=Ct(St(Bo(),1)),!Ut(t)){this.$state=0,this.$awaiter1=t,vt(V(K(this,null,()=>this,o=>{d(o,this)}),"$builder",o=>K(o,"$builder",()=>o.get().$builder,l=>{o.get().$builder=l}),!0),b(()=>t,o=>{t=o}),this,o=>o.MoveNext());return}}else t=this.$awaiter1,this.$awaiter1=null,this.$state=-1;xt(t)}finally{B(a)}}catch(o){throw L(a,o)===0&&($t.s_current=null),o}}e=this.$local$platform$2}finally{B(i)}}catch(a){if(L(i,a)===1){let l=a;this.$state=-2,this.$local$platform$2=null,Pt(this.$builder,l);return}else throw a}}this.$state=-2,this.$local$platform$2=null,Rt(this.$builder,e)}},Zr=class n{constructor(){y(this,["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions","System.Object"],n.prototype,null,"AwAUI.Browser.BrowserWindowOptions"),this.$backing$PreventContextMenu=!0,this.$backing$UseCoalescedEvents=!0,this.$backing$PauseWhenOffscreen=!0,this.$backing$SetsDocumentTitle=!0}$backing$OwnsCanvas=!1;$backing$PauseWhenOffscreen=!1;$backing$PreventContextMenu=!1;$backing$SetsDocumentTitle=!1;$backing$Transparent=!1;$backing$UseCoalescedEvents=!1;$backing$WebGL=!1;get_Transparent(){return this.$backing$Transparent}get_PreventContextMenu(){return this.$backing$PreventContextMenu}get_UseCoalescedEvents(){return this.$backing$UseCoalescedEvents}get_PauseWhenOffscreen(){return this.$backing$PauseWhenOffscreen}get_OwnsCanvas(){return this.$backing$OwnsCanvas}get_WebGL(){return this.$backing$WebGL}set_WebGL(e){this.$backing$WebGL=!!e}},Ps=(n,...e)=>n.RequestDrain(...e),Rs=(n,...e)=>n.$lambda$RequestDrain$7_0(...e);A(new URL("./AwAUI/Browser/BrowserPlatform.js",import.meta.url).href,[["[AwAUI.Browser]<PrivateImplementationDetails>",Xr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher",Qr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c",dr.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",$t.prototype,null,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform/<CreateAsync>d__18",mr.prototype,mr.$copy,[],!1],["[AwAUI.Browser]AwAUI.Browser.BrowserWindowOptions",Zr.prototype,null,[],!1]],[["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher::RequestDrain|32/0/0/void|","System.Action",Ps],["[AwAUI.Browser]AwAUI.Browser.BrowserDispatcher/<>c::<RequestDrain>b__7_0|32/0/1/void<object>|","System.Threading.SendOrPostCallback",Rs]],[["[AwAUI.Browser]AwAUI.Browser.BrowserPlatform",$t,[["s_current","s_current",!1]]]],["../Platform/PlatformBackend.js","../Threading/IDispatcher.js","./AttachResult.js","./BrowserLauncher.js","./BrowserLocationHistoryService.js","./BrowserNotifications.js","./BrowserPreferences.js","./BrowserScreens.js","./BrowserStorageProvider.js","./BrowserTextInput.js","./BrowserWindow.js","./DispatchQueue.js"],null);function ec(n){return R(j(Float64Array),n,"System.Double",null)}export{ji as a,rl as b,il as c,al as d,Dd as e,$s as f,Gd as g,qi as h,Fd as i,ws as j,Ss as k,Or as l,Mr as m,Wr as n,$t as o,Zr as p,Pr as q,an as r,tt as s,Rr as t,Nt as u,Pe as v,ff as w,df as x};
